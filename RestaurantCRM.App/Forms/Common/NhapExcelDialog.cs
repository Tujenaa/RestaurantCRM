using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Controls;
using RestaurantCRM.AdminApp.Helpers;
using RestaurantCRM.AdminApp.Models;
using RestaurantCRM.AdminApp.Services;

namespace RestaurantCRM.AdminApp.Forms.Common
{
    /// <summary>
    /// Nhập danh mục từ file Excel: tải file mẫu → chọn file → xem trước (server kiểm tra từng dòng) → nhập dòng hợp lệ.
    /// Hộp thoại chỉ hiển thị; đọc file, kiểm tra và lưu dữ liệu đều do API (tầng nghiệp vụ) thực hiện.
    /// </summary>
    public class NhapExcelDialog : CrmDialog
    {
        private const int DlgWidth = 980;

        private readonly string _loai;
        private readonly string _tenDanhMuc;
        private readonly XuatNhapService _service = new XuatNhapService();

        private readonly Button _btnMau;
        private readonly Button _btnChon;
        private readonly Button _btnXuatLoi;
        private readonly Label _lblFile;
        private readonly Label _lblTomTat;
        private readonly DataGridView _grid = new DataGridView();

        private string _duongDan;
        private List<string> _cot = new List<string>();
        private List<DongNhapExcelDto> _dong = new List<DongNhapExcelDto>();
        private bool _daNhap;

        /// <summary>true nếu đã thêm được ít nhất 1 dòng → màn gọi cần tải lại danh sách.</summary>
        public bool CoThayDoi { get; private set; }

        /// <param name="loai">Một trong <see cref="XuatNhapService.LoaiNguyenLieu"/>, <see cref="XuatNhapService.LoaiMonAn"/>, <see cref="XuatNhapService.LoaiNhaCungCap"/>.</param>
        /// <param name="tenDanhMuc">Tên hiển thị, ví dụ "nguyên liệu".</param>
        public NhapExcelDialog(string loai, string tenDanhMuc)
            : base("Nhập " + tenDanhMuc + " từ Excel",
                   "Tải file mẫu, điền dữ liệu rồi chọn file để kiểm tra. Chỉ các dòng hợp lệ được thêm vào hệ thống.",
                   DlgWidth, 470, "Nhập dữ liệu", "Đóng")
        {
            _loai = loai;
            _tenDanhMuc = tenDanhMuc;
            int W = DlgWidth - Gutter * 2;

            _btnMau = MakeButton("Tải file mẫu", ButtonSkin.Kind.Secondary, 110);
            _btnMau.Location = new Point(0, 0);
            _btnMau.Click += async (s, e) => await TaiMauAsync();
            Body.Controls.Add(_btnMau);

            _btnChon = MakeButton("Chọn file Excel…", ButtonSkin.Kind.Primary, 130);
            _btnChon.Location = new Point(_btnMau.Right + 10, 0);
            _btnChon.Click += async (s, e) => await ChonFileAsync();
            Body.Controls.Add(_btnChon);

            _lblFile = new Label
            {
                AutoSize = false,
                AutoEllipsis = true,
                UseMnemonic = false,
                Location = new Point(_btnChon.Right + 14, 8),
                Size = new Size(W - _btnChon.Right - 14, 20),
                ForeColor = ThemeManager.Muted,
                Text = "Chưa chọn file."
            };
            Body.Controls.Add(_lblFile);

            _lblTomTat = new Label
            {
                AutoSize = false,
                UseMnemonic = false,
                Location = new Point(0, 46),
                Size = new Size(W, 22),
                Font = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold),
                ForeColor = ThemeManager.Ink2
            };
            Body.Controls.Add(_lblTomTat);

            _grid.SetBounds(0, 74, W, 386);
            _grid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.RowHeadersVisible = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            _grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            UiStyler.StyleGrid(_grid);
            Body.Controls.Add(_grid);

            _btnXuatLoi = AddLeftButton("Xuất danh sách lỗi", ButtonSkin.Kind.Ghost);
            _btnXuatLoi.Visible = false;
            _btnXuatLoi.Click += async (s, e) => await ExportActions.XuatAsync(_btnXuatLoi, TaoBangLoi, false);

            PrimaryButton.Enabled = false;
            PrimaryButton.Click += async (s, e) => await NhapAsync();
        }

        /// <summary>
        /// Nút "Nhập Excel" cho màn danh sách. Trả về null nếu tài khoản không có <paramref name="maQuyen"/>
        /// (API vẫn kiểm tra lại quyền). Đóng hộp thoại mà đã thêm được dữ liệu thì gọi <paramref name="taiLai"/>.
        /// </summary>
        public static Button TaoNut(Control owner, string loai, string tenDanhMuc, string maQuyen, Func<Task> taiLai)
        {
            if (!UserSession.HasPermission(maQuyen)) return null;
            var btn = new Button { Text = "Nhập Excel" };
            btn.Click += async (s, e) =>
            {
                bool coThayDoi;
                using (var dlg = new NhapExcelDialog(loai, tenDanhMuc))
                {
                    Notify.ShowDialog(dlg, owner);
                    coThayDoi = dlg.CoThayDoi;
                }
                if (coThayDoi && taiLai != null) await taiLai();
            };
            return btn;
        }

        private async Task TaiMauAsync()
        {
            await ExportActions.TaiVaLuuAsync(_btnMau, () => _service.TaiMauAsync(_loai), ExportActions.FilterExcel);
        }

        private async Task ChonFileAsync()
        {
            using (var dlg = new OpenFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", Title = "Chọn file Excel nhập " + _tenDanhMuc, RestoreDirectory = true })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                _duongDan = dlg.FileName;
            }
            _lblFile.Text = Path.GetFileName(_duongDan);
            _daNhap = false;
            await XemTruocAsync();
        }

        private async Task XemTruocAsync()
        {
            SetBusy(true, "Đang kiểm tra...");
            _lblTomTat.ForeColor = ThemeManager.Muted;
            _lblTomTat.Text = "Đang đọc và kiểm tra file...";
            (bool Success, string Message, NhapExcelXemTruocDto Data) kq;
            try { kq = await _service.XemTruocAsync(_loai, _duongDan); }
            finally { SetBusy(false); }
            if (IsDisposed) return;

            if (!kq.Success || kq.Data == null)
            {
                HienThi(new List<string>(), new List<DongNhapExcelDto>());
                _lblTomTat.ForeColor = ThemeManager.Red;
                _lblTomTat.Text = kq.Message ?? "Không đọc được file.";
                PrimaryButton.Enabled = false;
                return;
            }

            HienThi(kq.Data.Cot, kq.Data.Dong);
            _lblTomTat.ForeColor = kq.Data.SoLoi > 0 ? ThemeManager.Amber : ThemeManager.Green;
            _lblTomTat.Text = kq.Data.SoHopLe + " dòng hợp lệ · " + kq.Data.SoLoi + " dòng lỗi"
                              + (kq.Data.SoLoi > 0 ? " (dòng lỗi sẽ được bỏ qua — sửa trong file rồi chọn lại nếu cần)" : "");
            PrimaryButton.Enabled = kq.Data.SoHopLe > 0;
            SetPrimaryText(kq.Data.SoHopLe > 0 ? "Nhập " + kq.Data.SoHopLe + " dòng" : "Nhập dữ liệu");
        }

        private async Task NhapAsync()
        {
            if (_daNhap || string.IsNullOrEmpty(_duongDan)) return;
            int soHopLe = _dong.Count(d => d.HopLe);
            if (!Notify.Confirm(this, "Thêm " + soHopLe + " " + _tenDanhMuc + " hợp lệ vào hệ thống?", "Xác nhận nhập")) return;

            SetBusy(true, "Đang nhập...");
            (bool Success, string Message, NhapExcelKetQuaDto Data) kq;
            try { kq = await _service.NhapAsync(_loai, _duongDan); }
            finally { SetBusy(false); }
            if (IsDisposed) return;

            if (!kq.Success || kq.Data == null)
            {
                Notify.Error(this, kq.Message ?? "Nhập dữ liệu thất bại.");
                return;
            }

            _daNhap = true;
            CoThayDoi = kq.Data.ThanhCong > 0;
            HienThi(kq.Data.Cot, kq.Data.Dong, true);
            PrimaryButton.Enabled = false;
            SetPrimaryText("Đã nhập");
            _lblTomTat.ForeColor = kq.Data.ThatBai > 0 ? ThemeManager.Amber : ThemeManager.Green;
            _lblTomTat.Text = "Đã thêm " + kq.Data.ThanhCong + " " + _tenDanhMuc + " · " + kq.Data.ThatBai + " dòng không thêm được";
            if (kq.Data.ThatBai == 0) Notify.Success(this, "Đã thêm " + kq.Data.ThanhCong + " " + _tenDanhMuc + ".");
        }

        private void HienThi(List<string> cot, List<DongNhapExcelDto> dong, bool ketQuaNhap = false)
        {
            _cot = cot ?? new List<string>();
            _dong = dong ?? new List<DongNhapExcelDto>();

            _grid.SuspendLayout();
            _grid.Rows.Clear();
            _grid.Columns.Clear();
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Dòng", Width = 56, SortMode = DataGridViewColumnSortMode.NotSortable });
            foreach (var c in _cot)
                _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = c, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 100, SortMode = DataGridViewColumnSortMode.NotSortable });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kết quả", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 150, SortMode = DataGridViewColumnSortMode.NotSortable });

            foreach (var d in _dong)
            {
                var values = new List<object> { d.SoDong };
                for (int i = 0; i < _cot.Count; i++) values.Add(i < d.GiaTri.Count ? d.GiaTri[i] : "");
                values.Add(d.HopLe ? (ketQuaNhap ? "✓ Đã thêm" : "✓ Hợp lệ") : "✗ " + d.Loi);
                int r = _grid.Rows.Add(values.ToArray());
                if (!d.HopLe)
                {
                    _grid.Rows[r].DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
                    _grid.Rows[r].Cells[_grid.Columns.Count - 1].Style.ForeColor = ThemeManager.Red;
                }
                else
                {
                    _grid.Rows[r].Cells[_grid.Columns.Count - 1].Style.ForeColor = ThemeManager.Green;
                }
            }
            _grid.ResumeLayout();
            _btnXuatLoi.Visible = _dong.Any(d => !d.HopLe);
        }

        /// <summary>Các dòng lỗi (kèm lý do) để người dùng sửa lại trong Excel.</summary>
        private BangDuLieuDto TaoBangLoi()
        {
            var bang = new BangDuLieuDto
            {
                TieuDe = "Dòng lỗi khi nhập " + _tenDanhMuc,
                PhuDe = "File: " + Path.GetFileName(_duongDan ?? "")
            };
            bang.Cot.Add(new CotDuLieuDto { TieuDe = "Dòng trong file", Kieu = KieuCot.So });
            foreach (var c in _cot) bang.Cot.Add(new CotDuLieuDto { TieuDe = c, Kieu = KieuCot.Chu });
            bang.Cot.Add(new CotDuLieuDto { TieuDe = "Lỗi", Kieu = KieuCot.Chu });
            foreach (var d in _dong.Where(x => !x.HopLe))
            {
                var row = new List<string> { d.SoDong.ToString() };
                for (int i = 0; i < _cot.Count; i++) row.Add(i < d.GiaTri.Count ? d.GiaTri[i] : null);
                row.Add(d.Loi);
                bang.Dong.Add(row);
            }
            return bang;
        }
    }
}
