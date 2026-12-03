using System.Globalization;
using ClosedXML.Excel;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.DTOs;

namespace RestaurantCRM.DataAccess.TepTin;

/// <summary>Đọc / ghi file .xlsx bằng ClosedXML.</summary>
public sealed class ClosedXmlTepExcel : ITepExcel
{
    private static readonly XLColor MauHeader = XLColor.FromHtml("#2563EB");
    private static readonly XLColor MauVien = XLColor.FromHtml("#CBD5E1");
    private static readonly XLColor MauSoc = XLColor.FromHtml("#F1F5F9");

    public byte[] Ghi(BangDuLieu bang)
    {
        int soCot = Math.Max(1, bang.Cot.Count);
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("DuLieu");
        ws.Style.Font.FontName = "Arial";
        ws.Style.Font.FontSize = 10;

        int r = 1;
        var tieuDe = ws.Range(r, 1, r, soCot).Merge();
        tieuDe.Value = bang.TieuDe;
        tieuDe.Style.Font.SetBold().Font.SetFontSize(14);
        r++;
        if (!string.IsNullOrWhiteSpace(bang.PhuDe))
        {
            var phuDe = ws.Range(r, 1, r, soCot).Merge();
            phuDe.Value = bang.PhuDe;
            phuDe.Style.Font.SetItalic().Alignment.SetWrapText(true);
            ws.Row(r).Height = bang.PhuDe!.Length > 120 ? 30 : 15;
            r++;
        }
        ws.Cell(r, 1).Value = "Ngày xuất: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        ws.Cell(r, 1).Style.Font.SetFontColor(XLColor.Gray);
        r += 2;

        int dongHeader = r;
        for (int c = 0; c < bang.Cot.Count; c++)
        {
            var cell = ws.Cell(r, c + 1);
            cell.Value = bang.Cot[c].TieuDe;
            cell.Style.Font.SetBold().Font.SetFontColor(XLColor.White)
                .Fill.SetBackgroundColor(MauHeader)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                .Alignment.SetWrapText(true);
        }
        ws.Row(r).Height = 22;

        foreach (var dong in bang.Dong)
        {
            r++;
            for (int c = 0; c < bang.Cot.Count; c++)
            {
                var v = c < dong.Count ? dong[c] : null;
                if (string.IsNullOrWhiteSpace(v)) continue;
                GhiO(ws.Cell(r, c + 1), v, bang.Cot[c].Kieu);
            }
            if ((r - dongHeader) % 2 == 0) ws.Range(r, 1, r, soCot).Style.Fill.SetBackgroundColor(MauSoc);
        }

        if (bang.Cot.Count > 0)
        {
            var vung = ws.Range(dongHeader, 1, Math.Max(r, dongHeader), soCot);
            vung.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetOutsideBorderColor(MauVien)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorderColor(MauVien);
            if (bang.Dong.Count > 0) vung.SetAutoFilter();
            ws.SheetView.FreezeRows(dongHeader);
            ws.Columns(1, soCot).AdjustToContents(dongHeader, Math.Max(r, dongHeader));
            foreach (var col in ws.Columns(1, soCot))
            {
                if (col.Width > 60) { col.Width = 60; col.Style.Alignment.SetWrapText(true); }
                if (col.Width < 8) col.Width = 8;
            }
        }

        if (!string.IsNullOrWhiteSpace(bang.GhiChuCuoi))
        {
            r += 2;
            var gc = ws.Range(r, 1, r, soCot).Merge();
            gc.Value = bang.GhiChuCuoi;
            gc.Style.Font.SetBold();
        }

        ws.PageSetup.PageOrientation = bang.Cot.Count > 6 ? XLPageOrientation.Landscape : XLPageOrientation.Portrait;
        ws.PageSetup.FitToPages(1, 0);
        ws.PageSetup.SetRowsToRepeatAtTop(dongHeader, dongHeader);

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    private static void GhiO(IXLCell cell, string v, KieuCot kieu)
    {
        if (kieu == KieuCot.So && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var so))
        {
            cell.Value = so;
            cell.Style.NumberFormat.Format = so == Math.Floor(so) ? "#,##0" : "#,##0.##";
            return;
        }
        if (kieu == KieuCot.Ngay && DateTime.TryParse(v, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var ngay))
        {
            cell.Value = ngay;
            cell.Style.NumberFormat.Format = ngay.TimeOfDay == TimeSpan.Zero ? "dd/MM/yyyy" : "dd/MM/yyyy HH:mm";
            cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            return;
        }
        // Giữ nguyên chữ (kể cả SĐT bắt đầu bằng 0, mã số) – không để Excel tự đổi sang số
        cell.Value = v;
    }

    public List<(int SoDong, string[] GiaTri)> Doc(Stream tep, int toiDaDong)
    {
        XLWorkbook wb;
        try
        {
            wb = new XLWorkbook(tep);
        }
        catch (Exception ex)
        {
            throw new InvalidDataException("File Excel không hợp lệ.", ex);
        }

        using (wb)
        {
            var ws = wb.Worksheets.FirstOrDefault();
            var kq = new List<(int, string[])>();
            var vung = ws?.RangeUsed();
            if (vung == null) return kq;

            int cotDau = vung.FirstColumn().ColumnNumber();
            int cotCuoi = vung.LastColumn().ColumnNumber();
            int dongDau = vung.FirstRow().RowNumber();
            int dongCuoi = Math.Min(vung.LastRow().RowNumber(), dongDau + toiDaDong - 1);

            for (int r = dongDau; r <= dongCuoi; r++)
            {
                var gt = new string[cotCuoi - cotDau + 1];
                for (int c = cotDau; c <= cotCuoi; c++)
                    gt[c - cotDau] = DocO(ws!.Cell(r, c));
                kq.Add((r, gt));
            }
            return kq;
        }
    }

    private static string DocO(IXLCell cell)
    {
        try
        {
            var v = cell.Value;
            return v.Type switch
            {
                XLDataType.Number => v.GetNumber().ToString(CultureInfo.InvariantCulture),
                XLDataType.DateTime => v.GetDateTime().ToString("s", CultureInfo.InvariantCulture),
                XLDataType.Boolean => v.GetBoolean() ? "TRUE" : "FALSE",
                XLDataType.Blank => "",
                XLDataType.Error => "",
                _ => cell.GetString()
            };
        }
        catch
        {
            // Ô công thức tính lỗi... → coi như trống
            return "";
        }
    }
}
