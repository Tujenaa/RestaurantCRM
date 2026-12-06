using RestaurantCRM.Shared;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Controls;
using RestaurantCRM.AdminApp.Helpers;
using RestaurantCRM.AdminApp.Models;
using RestaurantCRM.AdminApp.Services;

namespace RestaurantCRM.AdminApp.Forms.Kho
{
    /// <summary>
    /// Thẻ kho: toàn bộ biến động của 1 nguyên liệu theo thời gian (nhập, xuất bán, hoàn hủy, xuất hủy, kiểm kê...).
    /// Mỗi dòng có tồn sau biến động, nên luôn truy được vì sao tồn kho ra con số hiện tại.
    /// </summary>
    public class TheKhoDialog : CrmDialog
    {
        private const int DialogWidth = 1000;

        private readonly KhoService _khoService;
        private readonly string _maNguyenLieu;
        private readonly DateTimePicker _dtTu = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", ShowCheckBox = true };
        private readonly DateTimePicker _dtDen = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", ShowCheckBox = true };
        private readonly DataGridView _grid = new DataGridView();
        private readonly Label _lblTong = new Label();

        public TheKhoDialog(KhoService khoService, string maNguyenLieu, string tenNguyenLieu)
            : base("Thẻ kho: " + (tenNguyenLieu ?? maNguyenLieu),
                   "Lịch sử nhập / xuất của nguyên liệu " + maNguyenLieu + ". Cột \"Tồn sau\" là tồn kho ngay sau mỗi biến động.",
                   DialogWidth, 470, null, "Đóng")
        {
            _khoService = khoService;
            _maNguyenLieu = maNguyenLieu;

            const int L = Gutter, W = DialogWidth - Gutter * 2;
            Field(Body, "Từ ngày", _dtTu, L, 6, 150);
            Field(Body, "Đến ngày", _dtDen, L + 166, 6, 150);
            var btnXem = MakeButton("Xem", ButtonSkin.Kind.Soft, 80);
            btnXem.Location = new Point(L + 332, 31);
            Body.Controls.Add(btnXem);

            _lblTong.Location = new Point(L + 430, 36);
            _lblTong.Size = new Size(W - 430, 20);
            _lblTong.TextAlign = ContentAlignment.MiddleRight;
            _lblTong.Font = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold);
            _lblTong.ForeColor = ThemeManager.Ink2;
            Body.Controls.Add(_lblTong);

            _dtTu.Value = DateTime.Today.AddMonths(-1);
            _dtTu.Checked = false;
            _dtDen.Value = DateTime.Today;
            _dtDen.Checked = false;

            _grid.Location = new Point(L, 76);
            _grid.Size = new Size(W, 380);
            Body.Controls.Add(_grid);
            DungLuoi();

            btnXem.Click += async (s, e) => await TaiAsync();
            Shown += async (s, e) => await TaiAsync();
        }

        private void DungLuoi()
        {
            UiStyler.StyleGrid(_grid);
            _grid.AutoGenerateColumns = false;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            var right = DataGridViewContentAlignment.MiddleRight;
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ThoiGian", HeaderText = "Thời gian", FillWeight = 14, DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" } });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { Name = "colLoai", DataPropertyName = "LoaiHienThi", HeaderText = "Loại", FillWeight = 13 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nhap", HeaderText = "Nhập", FillWeight = 8, DefaultCellStyle = { Alignment = right, ForeColor = ThemeManager.Green } });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Xuat", HeaderText = "Xuất", FillWeight = 8, DefaultCellStyle = { Alignment = right, ForeColor = ThemeManager.Red } });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TonSau", HeaderText = "Tồn sau", FillWeight = 9, DefaultCellStyle = { Alignment = right, Font = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold) } });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DonGia", HeaderText = "Đơn giá", FillWeight = 10, DefaultCellStyle = { Format = "#,##0", Alignment = right, NullValue = "—" } });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaChungTu", HeaderText = "Chứng từ", FillWeight = 12, DefaultCellStyle = { NullValue = "—" } });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NhanVienHienThi", HeaderText = "Nhân viên", FillWeight = 12 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "GhiChu", HeaderText = "Ghi chú", FillWeight = 24 });
            // Nhập / Xuất / Tồn sau: số tròn hiện số nguyên, có phần lẻ thì 2 chữ số thập phân
            _grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || !(e.Value is decimal v)) return;
                var cot = _grid.Columns[e.ColumnIndex].DataPropertyName;
                if (cot != "Nhap" && cot != "Xuat" && cot != "TonSau") return;
                e.Value = DonViTinhHelper.HienThi(v);
                e.FormattingApplied = true;
            };
        }

        private async Task TaiAsync()
        {
            DateTime? tu = _dtTu.Checked ? _dtTu.Value.Date : (DateTime?)null;
            DateTime? den = _dtDen.Checked ? _dtDen.Value.Date : (DateTime?)null;
            if (tu.HasValue && den.HasValue && tu > den)
            {
                Notify.Warn(this, "\"Từ ngày\" phải trước hoặc bằng \"Đến ngày\".");
                return;
            }

            UseWaitCursor = true;
            try
            {
                var tk = await _khoService.GetTheKhoAsync(_maNguyenLieu, tu, den);
                if (IsDisposed) return;
                if (tk == null)
                {
                    _lblTong.Text = "";
                    Notify.Error(this, "Không tải được thẻ kho. Vui lòng kiểm tra kết nối API.");
                    return;
                }

                // Mới nhất lên đầu cho dễ xem
                _grid.DataSource = tk.ChiTiet.OrderByDescending(d => d.ThoiGian).ThenByDescending(d => d.MaLichSu).ToList();
                var dvt = string.IsNullOrWhiteSpace(tk.DonViTinh) ? "" : " " + tk.DonViTinh;
                _lblTong.Text = $"{tk.ChiTiet.Count} dòng  ·  Nhập: {DonViTinhHelper.HienThi(tk.TongNhap)}{dvt}  ·  Xuất: {DonViTinhHelper.HienThi(tk.TongXuat)}{dvt}  ·  Tồn hiện tại: {DonViTinhHelper.HienThi(tk.TonHienTai)}{dvt}";
            }
            finally
            {
                if (!IsDisposed) UseWaitCursor = false;
            }
        }
    }
}
