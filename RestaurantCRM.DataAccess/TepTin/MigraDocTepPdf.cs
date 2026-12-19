using System.Globalization;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.DTOs;

namespace RestaurantCRM.DataAccess.TepTin;

/// <summary>Tạo PDF bằng PDFsharp/MigraDoc, font Arial của Windows (hiển thị đủ tiếng Việt).</summary>
public sealed class MigraDocTepPdf : ITepPdf
{
    private const string Font = "Arial";
    private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
    private static readonly Color MauHeader = Color.FromRgb(0x25, 0x63, 0xEB);
    private static readonly Color MauSoc = Color.FromRgb(0xF1, 0xF5, 0xF9);
    private static readonly Color MauVien = Color.FromRgb(0xCB, 0xD5, 0xE1);
    private static readonly object KhoaFont = new();
    private static bool _daCaiFont;

    public MigraDocTepPdf()
    {
        lock (KhoaFont)
        {
            if (_daCaiFont) return;
            // PDFsharp 6 (bản Core) cần chỉ định nguồn font: dùng font hệ thống khi chạy trên Windows
            if (GlobalFontSettings.FontResolver == null)
                GlobalFontSettings.UseWindowsFontsUnderWindows = true;
            _daCaiFont = true;
        }
    }

    // ── Bảng dữ liệu ────────────────────────────────────────────────────────────

    public byte[] GhiBang(BangDuLieu bang)
    {
        var doc = TaoTaiLieu(bang.TieuDe);
        var sec = doc.AddSection();
        bool ngang = bang.Cot.Count > 6;
        CaiTrang(sec, ngang);
        ChanTrang(sec);

        var p = sec.AddParagraph(bang.TieuDe);
        p.Format.Font.Size = 15;
        p.Format.Font.Bold = true;
        if (!string.IsNullOrWhiteSpace(bang.PhuDe))
        {
            p = sec.AddParagraph(bang.PhuDe!);
            p.Format.Font.Italic = true;
            p.Format.SpaceBefore = Unit.FromPoint(2);
        }
        p = sec.AddParagraph("Ngày xuất: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + "   ·   Số dòng: " + bang.Dong.Count.ToString("N0", Vi));
        p.Format.Font.Color = Colors.Gray;
        p.Format.SpaceBefore = Unit.FromPoint(2);
        p.Format.SpaceAfter = Unit.FromPoint(8);

        double rongTrang = (ngang ? 29.7 : 21.0) - 2.4;
        var doRong = TinhDoRong(bang, rongTrang);
        float coChu = bang.Cot.Count > 10 ? 7.5f : 9f;

        var table = sec.AddTable();
        table.Borders.Width = 0.5;
        table.Borders.Color = MauVien;
        table.Format.Font.Size = coChu;
        table.TopPadding = Unit.FromPoint(2);
        table.BottomPadding = Unit.FromPoint(2);
        for (int c = 0; c < bang.Cot.Count; c++)
        {
            var col = table.AddColumn(Unit.FromCentimeter(doRong[c]));
            col.Format.Alignment = bang.Cot[c].Kieu switch
            {
                KieuCot.So => ParagraphAlignment.Right,
                KieuCot.Ngay => ParagraphAlignment.Center,
                _ => ParagraphAlignment.Left
            };
        }

        var header = table.AddRow();
        header.HeadingFormat = true;          // lặp lại header ở mỗi trang
        header.Shading.Color = MauHeader;
        header.Format.Font.Bold = true;
        header.Format.Font.Color = Colors.White;
        header.VerticalAlignment = VerticalAlignment.Center;
        for (int c = 0; c < bang.Cot.Count; c++)
        {
            header.Cells[c].AddParagraph(bang.Cot[c].TieuDe);
            header.Cells[c].Format.Alignment = ParagraphAlignment.Center;
        }

        for (int i = 0; i < bang.Dong.Count; i++)
        {
            var dong = bang.Dong[i];
            var row = table.AddRow();
            if (i % 2 == 1) row.Shading.Color = MauSoc;
            for (int c = 0; c < bang.Cot.Count; c++)
            {
                var v = c < dong.Count ? dong[c] : null;
                row.Cells[c].AddParagraph(DinhDang(v, bang.Cot[c].Kieu));
            }
        }

        if (!string.IsNullOrWhiteSpace(bang.GhiChuCuoi))
        {
            p = sec.AddParagraph(bang.GhiChuCuoi!);
            p.Format.SpaceBefore = Unit.FromPoint(10);
            p.Format.Font.Bold = true;
        }

        return XuatFile(doc);
    }

    /// <summary>Chia bề rộng trang theo độ dài nội dung từng cột (có chặn trên/dưới).</summary>
    private static double[] TinhDoRong(BangDuLieu bang, double tong)
    {
        int n = bang.Cot.Count;
        var w = new double[n];
        for (int c = 0; c < n; c++)
        {
            int dai = (bang.Cot[c].TieuDe ?? "").Length;
            foreach (var d in bang.Dong.Take(300))
            {
                var v = c < d.Count ? DinhDang(d[c], bang.Cot[c].Kieu) : "";
                if (v.Length > dai) dai = v.Length;
            }
            w[c] = Math.Clamp(dai, 4, 40);
        }
        double sum = w.Sum();
        return w.Select(x => x / sum * tong).ToArray();
    }

    private static string DinhDang(string? v, KieuCot kieu)
    {
        if (string.IsNullOrWhiteSpace(v)) return "";
        if (kieu == KieuCot.So && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var so))
            return so.ToString(so == Math.Floor(so) ? "#,##0" : "#,##0.##", Vi);
        if (kieu == KieuCot.Ngay && DateTime.TryParse(v, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var ngay))
            return ngay.ToString(ngay.TimeOfDay == TimeSpan.Zero ? "dd/MM/yyyy" : "dd/MM/yyyy HH:mm");
        return v;
    }

    // ── Hóa đơn ─────────────────────────────────────────────────────────────────

    public byte[] GhiHoaDon(HoaDonQuanTriChiTietDto hd, string tenNhaHang)
    {
        var doc = TaoTaiLieu("Hóa đơn " + hd.MaHoaDon);
        var sec = doc.AddSection();
        CaiTrang(sec, false);
        ChanTrang(sec);

        var p = sec.AddParagraph(tenNhaHang);
        p.Format.Alignment = ParagraphAlignment.Center;
        p.Format.Font.Size = 13;
        p.Format.Font.Bold = true;
        p = sec.AddParagraph("HÓA ĐƠN BÁN HÀNG");
        p.Format.Alignment = ParagraphAlignment.Center;
        p.Format.Font.Size = 18;
        p.Format.Font.Bold = true;
        p.Format.SpaceBefore = Unit.FromPoint(6);
        p = sec.AddParagraph("Số: " + hd.MaHoaDon);
        p.Format.Alignment = ParagraphAlignment.Center;
        p.Format.SpaceAfter = Unit.FromPoint(12);

        // Thông tin chung
        var info = sec.AddTable();
        info.Borders.Visible = false;
        info.AddColumn(Unit.FromCentimeter(3.6));
        info.AddColumn(Unit.FromCentimeter(14.6));
        void DongTt(string nhan, string? giaTri)
        {
            if (string.IsNullOrWhiteSpace(giaTri)) return;
            var r = info.AddRow();
            r.Cells[0].AddParagraph(nhan).Format.Font.Bold = true;
            r.Cells[1].AddParagraph(giaTri!);
        }
        DongTt("Ngày đặt:", hd.NgayDat?.ToString("dd/MM/yyyy HH:mm"));
        DongTt("Khách hàng:", hd.KhachHang?.HoTen ?? "Khách lẻ");
        DongTt("Điện thoại:", hd.KhachHang?.SoDienThoai);
        DongTt("Nhân viên:", hd.NhanVienPhuTrach);
        DongTt("Giao tới:", hd.DiaChiGiao);
        DongTt("Trạng thái:", hd.TrangThai);
        DongTt("Khuyến mãi:", hd.KhuyenMai);

        sec.AddParagraph().Format.SpaceAfter = Unit.FromPoint(6);

        // Chi tiết món
        var t = sec.AddTable();
        t.Borders.Width = 0.5;
        t.Borders.Color = MauVien;
        t.TopPadding = Unit.FromPoint(3);
        t.BottomPadding = Unit.FromPoint(3);
        double[] w = { 1.0, 6.1, 1.5, 2.8, 3.6, 3.2 };
        string[] h = { "STT", "Món", "SL", "Đơn giá", "Chiết khấu", "Thành tiền" };
        for (int i = 0; i < w.Length; i++)
            t.AddColumn(Unit.FromCentimeter(w[i])).Format.Alignment = i == 1 ? ParagraphAlignment.Left
                : i is 0 or 2 ? ParagraphAlignment.Center : ParagraphAlignment.Right;
        var hr = t.AddRow();
        hr.HeadingFormat = true;
        hr.Shading.Color = MauHeader;
        hr.Format.Font.Bold = true;
        hr.Format.Font.Color = Colors.White;
        for (int i = 0; i < h.Length; i++)
        {
            hr.Cells[i].AddParagraph(h[i]);
            hr.Cells[i].Format.Alignment = ParagraphAlignment.Center;
        }

        var chiTiet = (hd.ChiTiet ?? Enumerable.Empty<ChiTietHoaDonQuanTriDto>()).ToList();
        int stt = 0;
        foreach (var c in chiTiet)
        {
            var r = t.AddRow();
            r.Cells[0].AddParagraph((++stt).ToString());
            r.Cells[1].AddParagraph(c.TenMon ?? c.MaMon ?? "");
            r.Cells[2].AddParagraph((c.SoLuong ?? 0).ToString());
            r.Cells[3].AddParagraph(Tien(c.DonGiaGoc));
            if (c.TienGiamMon > 0)
            {
                var pGiam = r.Cells[4].AddParagraph("-" + Tien(c.TienGiamMon));
                string? nguon = c.LoaiChietKhau == "MON" ? "KM món"
                    : (c.LoaiChietKhau == "LOAI" ? "KM loại" : null);
                if (nguon != null || !string.IsNullOrWhiteSpace(c.MaKhuyenMai))
                {
                    var pSub = r.Cells[4].AddParagraph(
                        !string.IsNullOrWhiteSpace(c.MaKhuyenMai)
                            ? $"{nguon ?? "KM"} [{c.MaKhuyenMai}]"
                            : nguon!);
                    pSub.Format.Font.Size = 7.5;
                    pSub.Format.Font.Color = Colors.DimGray;
                }
            }
            else
            {
                r.Cells[4].AddParagraph("");
            }
            r.Cells[5].AddParagraph(Tien(c.ThanhTien));
        }
        if (chiTiet.Count == 0)
        {
            var r = t.AddRow();
            r.Cells[0].MergeRight = 5;
            r.Cells[0].AddParagraph("(Đơn hàng không có món)").Format.Alignment = ParagraphAlignment.Center;
        }

        // Tổng
        sec.AddParagraph().Format.SpaceAfter = Unit.FromPoint(4);
        var tong = sec.AddTable();
        tong.Borders.Visible = false;
        tong.AddColumn(Unit.FromCentimeter(12.2));
        tong.AddColumn(Unit.FromCentimeter(6.0)).Format.Alignment = ParagraphAlignment.Right;
        tong.TopPadding = Unit.FromPoint(2);
        void DongTong(string nhan, string giaTri, bool dam = false)
        {
            var r = tong.AddRow();
            var pa = r.Cells[0].AddParagraph(nhan);
            pa.Format.Alignment = ParagraphAlignment.Right;
            r.Cells[1].AddParagraph(giaTri);
            if (dam) { r.Format.Font.Bold = true; r.Format.Font.Size = 12; }
        }
        double tongGoc = chiTiet.Sum(c => c.DonGiaGoc * (c.SoLuong ?? 1));
        double tongCk = chiTiet.Sum(c => c.TienGiamMon);
        double tongHang = hd.TongTienHang ?? chiTiet.Sum(c => c.ThanhTien);
        if (tongCk > 0)
        {
            DongTong("Tiền món:", Tien(tongGoc));
            bool coMon = chiTiet.Any(c => c.TienGiamMon > 0 && c.LoaiChietKhau == "MON");
            bool coLoai = chiTiet.Any(c => c.TienGiamMon > 0 && c.LoaiChietKhau == "LOAI");
            string nhanCk = coMon && !coLoai ? "Chiết khấu món:"
                : (coLoai && !coMon ? "Chiết khấu loại:" : "Chiết khấu món/loại:");
            DongTong(nhanCk, "-" + Tien(tongCk));
        }
        else
        {
            DongTong("Tổng tiền hàng:", Tien(tongHang));
        }
        if ((hd.TienGiamVoucher ?? 0) > 0) DongTong("Giảm voucher:", "-" + Tien(hd.TienGiamVoucher ?? 0));
        DongTong("TỔNG THANH TOÁN:", Tien(hd.TongThanhToan ?? tongHang), true);
        var tt = (hd.ThanhToan ?? Enumerable.Empty<ThanhToanHoaDonDto>()).FirstOrDefault();
        if (tt != null && !string.IsNullOrWhiteSpace(tt.PhuongThuc))
            DongTong("Phương thức thanh toán:", tt.PhuongThuc + (string.IsNullOrWhiteSpace(tt.TrangThai) ? "" : " (" + tt.TrangThai + ")"));

        p = sec.AddParagraph("Cảm ơn quý khách – Hẹn gặp lại!");
        p.Format.Alignment = ParagraphAlignment.Center;
        p.Format.Font.Italic = true;
        p.Format.SpaceBefore = Unit.FromPoint(24);

        return XuatFile(doc);
    }

    private static string Tien(double v) => v.ToString("#,##0", Vi) + " đ";

    // ── Dùng chung ──────────────────────────────────────────────────────────────

    private static Document TaoTaiLieu(string tieuDe)
    {
        var doc = new Document();
        doc.Info.Title = tieuDe;
        doc.Info.Author = "RestaurantCRM";
        var normal = doc.Styles[StyleNames.Normal]!;
        normal.Font.Name = Font;
        normal.Font.Size = 10;
        return doc;
    }

    private static void CaiTrang(Section sec, bool ngang)
    {
        var ps = sec.PageSetup;
        ps.PageFormat = PageFormat.A4;
        ps.Orientation = ngang ? Orientation.Landscape : Orientation.Portrait;
        ps.LeftMargin = ps.RightMargin = Unit.FromCentimeter(1.2);
        ps.TopMargin = Unit.FromCentimeter(1.5);
        ps.BottomMargin = Unit.FromCentimeter(1.6);
        ps.FooterDistance = Unit.FromCentimeter(0.7);
    }

    private static void ChanTrang(Section sec)
    {
        var p = sec.Footers.Primary.AddParagraph();
        p.Format.Alignment = ParagraphAlignment.Center;
        p.Format.Font.Size = 8;
        p.Format.Font.Color = Colors.Gray;
        p.AddText("Trang ");
        p.AddPageField();
        p.AddText(" / ");
        p.AddNumPagesField();
    }

    private static byte[] XuatFile(Document doc)
    {
        var renderer = new PdfDocumentRenderer { Document = doc };
        renderer.RenderDocument();
        using var ms = new MemoryStream();
        renderer.PdfDocument.Save(ms, false);
        return ms.ToArray();
    }
}
