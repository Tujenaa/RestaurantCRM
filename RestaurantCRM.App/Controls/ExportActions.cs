using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Helpers;
using RestaurantCRM.AdminApp.Models;
using RestaurantCRM.AdminApp.Services;

namespace RestaurantCRM.AdminApp.Controls
{
    /// <summary>
    /// Nút "Xuất / In" dùng chung cho các màn danh sách: menu Xuất Excel / Xuất PDF / In.
    /// File Excel/PDF do API tạo; App chỉ lấy dữ liệu đang hiển thị, gửi lên và lưu file trả về.
    /// </summary>
    public static class ExportActions
    {
        public const string FilterExcel = "Excel (*.xlsx)|*.xlsx";
        public const string FilterPdf = "PDF (*.pdf)|*.pdf";

        /// <summary>Tạo nút; <paramref name="nguon"/> được gọi lúc bấm để lấy đúng dữ liệu đang hiển thị.</summary>
        public static Button CreateButton(Func<BangDuLieuDto> nguon, string text = "Xuất / In ▾")
        {
            var btn = new Button { Text = text, AutoSize = false, Height = 34, Width = 110, Cursor = Cursors.Hand, UseMnemonic = false };
            GanMenu(btn, nguon);
            return btn;
        }

        /// <summary>Bấm nút có sẵn → hiện menu Xuất Excel / Xuất PDF / In.</summary>
        public static void GanMenu(Control btn, Func<BangDuLieuDto> nguon)
        {
            var menu = new ContextMenuStrip { ShowImageMargin = false, Font = new Font(ThemeManager.FontFamily, 9.5F) };
            menu.Items.Add("Xuất Excel (.xlsx)", null, async (s, e) => await XuatAsync(btn, nguon, false));
            menu.Items.Add("Xuất PDF (.pdf)", null, async (s, e) => await XuatAsync(btn, nguon, true));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("In…", null, (s, e) => In(btn, nguon));
            btn.Click += (s, e) => menu.Show(btn, new Point(0, btn.Height));
            btn.Disposed += (s, e) => menu.Dispose();
        }

        /// <summary>Gắn nút "Xuất / In" nhỏ vào mép phải một nhãn tiêu đề bảng (màn có nhiều bảng).</summary>
        public static Button GanVaoTieuDe(Label tieuDe, Func<BangDuLieuDto> nguon)
        {
            var btn = CreateButton(nguon);
            ButtonSkin.SetKind(btn, ButtonSkin.Kind.Secondary);
            btn.Font = new Font(ThemeManager.FontFamily, 8.5F);
            btn.Dock = DockStyle.Right;
            btn.Width = 100;
            btn.Height = Math.Max(22, tieuDe.Height - 4);
            tieuDe.Controls.Add(btn);
            return btn;
        }

        public static async Task XuatAsync(Control owner, Func<BangDuLieuDto> nguon, bool pdf)
        {
            var bang = LayBang(owner, nguon);
            if (bang == null) return;
            var sv = new XuatNhapService();
            await TaiVaLuuAsync(owner, () => pdf ? sv.XuatPdfAsync(bang) : sv.XuatExcelAsync(bang), pdf ? FilterPdf : FilterExcel);
        }

        public static void In(Control owner, Func<BangDuLieuDto> nguon)
        {
            var bang = LayBang(owner, nguon);
            if (bang == null) return;
            try
            {
                GridPrinter.Preview(Notify.OwnerOf(owner), bang);
            }
            catch (Exception ex)
            {
                Notify.Error(owner, "Không in được: " + ex.Message + "\nHãy kiểm tra máy in đã được cài đặt.");
            }
        }

        private static BangDuLieuDto LayBang(Control owner, Func<BangDuLieuDto> nguon)
        {
            BangDuLieuDto bang;
            try { bang = nguon(); }
            catch (Exception ex) { Notify.Error(owner, "Không lấy được dữ liệu: " + ex.Message); return null; }
            if (bang == null || bang.Cot.Count == 0)
            {
                Notify.Warn(owner, "Không có dữ liệu để xuất.");
                return null;
            }
            if (bang.Dong.Count == 0 && !Notify.Confirm(owner, "Danh sách đang trống. Vẫn tiếp tục?")) return null;
            return bang;
        }

        /// <summary>Gọi API lấy file → hỏi nơi lưu → ghi file → hỏi mở file.</summary>
        public static async Task TaiVaLuuAsync(Control owner, Func<Task<(bool Success, string Message, TepTaiVe File)>> tai, string filter)
        {
            var cursor = owner.FindForm()?.Cursor ?? Cursors.Default;
            owner.Enabled = false;
            if (owner.FindForm() != null) owner.FindForm().Cursor = Cursors.WaitCursor;
            (bool Success, string Message, TepTaiVe File) kq;
            try { kq = await tai(); }
            finally
            {
                owner.Enabled = true;
                if (owner.FindForm() != null) owner.FindForm().Cursor = cursor;
            }

            if (!kq.Success || kq.File == null)
            {
                Notify.Error(owner, kq.Message ?? "Không tạo được file.");
                return;
            }

            using (var dlg = new SaveFileDialog { Filter = filter, FileName = kq.File.TenFile, OverwritePrompt = true, RestoreDirectory = true })
            {
                if (dlg.ShowDialog(Notify.OwnerOf(owner)) != DialogResult.OK) return;
                try
                {
                    File.WriteAllBytes(dlg.FileName, kq.File.NoiDung);
                }
                catch (IOException)
                {
                    Notify.Error(owner, "Không ghi được file. Có thể file đang được mở trong chương trình khác — hãy đóng file rồi thử lại.");
                    return;
                }
                catch (UnauthorizedAccessException)
                {
                    Notify.Error(owner, "Không có quyền ghi vào thư mục đã chọn. Hãy chọn thư mục khác.");
                    return;
                }

                if (Notify.Confirm(owner, "Đã lưu file:\n" + dlg.FileName + "\n\nMở file ngay?", "Xuất file thành công"))
                {
                    try { Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true }); }
                    catch (Exception ex) { Notify.Warn(owner, "Không mở được file: " + ex.Message); }
                }
            }
        }
    }
}
