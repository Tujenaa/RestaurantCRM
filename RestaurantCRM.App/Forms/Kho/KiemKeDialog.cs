using RestaurantCRM.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Controls;
using RestaurantCRM.AdminApp.Helpers;
using RestaurantCRM.AdminApp.Models;
using RestaurantCRM.AdminApp.Services;

namespace RestaurantCRM.AdminApp.Forms.Kho
{
    /// <summary>
    /// Phiếu kiểm kê: nhập số lượng đếm được thực tế, hệ thống ghi chênh lệch so với sổ kho (KIEM_KE).
    /// Dòng để trống cột Thực tế là "Chưa đếm" và sẽ bị bỏ qua khi lưu (tránh gửi nhầm số cũ chưa đếm).
    /// Dòng có chênh lệch bắt buộc có lý do (riêng hoặc ghi chú chung). Dòng khớp sổ không ghi gì.
    /// Chênh lệch cuối cùng do API tính lại tại thời điểm lưu (đơn hàng bán trong lúc đếm vẫn được tính đúng).
    /// </summary>
    public class KiemKeDialog : CrmDialog
    {
        private const int DialogWidth = 1020;
        private const TextFormatFlags TF = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;

        private static readonly Color EditHeaderBg = ColorTranslator.FromHtml("#FFF6EC");
        private static readonly Color RowSelBg = ColorTranslator.FromHtml("#FFF6EC");
        private static readonly Color DangerBorder = Color.FromArgb(245, 198, 203);
        private static readonly Color BlueSoft = ColorTranslator.FromHtml("#E6F2FE");
        private static readonly Color BlueInk = ColorTranslator.FromHtml("#2563EB");
        private static readonly Color NeutralPillBg = Color.FromArgb(241, 236, 231);

        public class Dong : INotifyPropertyChanged
        {
            private decimal? _tonThucTe;
            public string MaNguyenLieu { get; set; }
            public string TenNguyenLieu { get; set; }
            public string DonViTinh { get; set; }
            public decimal TonTheoSo { get; set; }
            public decimal? TonThucTe
            {
                get => _tonThucTe;
                set
                {
                    _tonThucTe = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TonThucTe)));
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ChenhLech)));
                }
            }
            public bool DaDem => TonThucTe.HasValue;
            public decimal? ChenhLech => TonThucTe.HasValue ? TonThucTe.Value - TonTheoSo : (decimal?)null;
            public bool CoLech => ChenhLech.HasValue && ChenhLech.Value != 0;
            public string LyDo { get; set; }
            public event PropertyChangedEventHandler PropertyChanged;
        }

        private readonly KhoService _khoService;
        private readonly List<TonKhoDto> _tonKho;
        private readonly BindingList<Dong> _dong = new BindingList<Dong>();

        private readonly ComboBox _cboNguyenLieu = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FormattingEnabled = true };
        private readonly NumericUpDown _numThucTe = new NumericUpDown { DecimalPlaces = 2, Maximum = 999999, Minimum = 0, TextAlign = HorizontalAlignment.Right };
        private readonly TextBox _txtGhiChu = new TextBox { MaxLength = 150 };
        private readonly DataGridView _grid = new DataGridView();
        private readonly KpiCard _kpiDaDem, _kpiKhop, _kpiLech, _kpiThieuLyDo;

        public KiemKeDialog(KhoService khoService, List<TonKhoDto> tonKho, string maNguyenLieuChon = null)
            : base("Kiểm kê kho",
                   "Nhập số lượng đếm được thực tế. Dòng để trống là chưa đếm và sẽ được bỏ qua khi lưu.",
                   DialogWidth, 558, "Lưu kiểm kê", "Đóng")
        {
            _khoService = khoService;
            _tonKho = (tonKho ?? new List<TonKhoDto>())
                .Where(x => !string.Equals(x.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase) || x.SoLuongTon != 0)
                .OrderBy(x => x.TenNguyenLieu).ToList();

            const int L = Gutter, W = DialogWidth - Gutter * 2;

            // 1. Khung chọn nguyên liệu và nhập số đếm
            var inputCard = new RoundedPanel
            {
                Bounds = new Rectangle(L, 12, W, 86),
                Radius = 10,
                FillColor = ThemeManager.Surface2,
                BorderColor = ThemeManager.Line
            };
            Body.Controls.Add(inputCard);

            AddRequiredLabel(inputCard, "Nguyên liệu", 16, 14);
            _cboNguyenLieu.Font = new Font(ThemeManager.FontFamily, 9.5F);
            _cboNguyenLieu.SetBounds(16, 41, 444, 25);
            inputCard.Controls.Add(_cboNguyenLieu);

            AddRequiredLabel(inputCard, "Tồn thực tế đếm được", 476, 14);
            _numThucTe.Font = new Font(ThemeManager.FontFamily, 9.5F);
            _numThucTe.SetBounds(476, 41, 174, 25);
            inputCard.Controls.Add(_numThucTe);

            var btnThem = MakeButton("Thêm", ButtonSkin.Kind.Soft, 88);
            ButtonSkin.HideIcon(btnThem);
            btnThem.SetBounds(664, 35, 88, 36);
            inputCard.Controls.Add(btnThem);

            var btnTatCa = MakeButton("Thêm tất cả nguyên liệu", ButtonSkin.Kind.Secondary, 192);
            ButtonSkin.HideIcon(btnTatCa);
            btnTatCa.SetBounds(764, 35, W - 764 - 16, 36);
            inputCard.Controls.Add(btnTatCa);

            // 2. Dải 4 thẻ thống kê nhanh
            int kpiY = 110, kpiH = 44, kpiGap = 12, kpiW = (W - kpiGap * 3) / 4;
            _kpiDaDem = new KpiCard("Đã đếm") { Bounds = new Rectangle(L, kpiY, kpiW, kpiH) };
            _kpiKhop = new KpiCard("Khớp sổ") { Bounds = new Rectangle(L + (kpiW + kpiGap), kpiY, kpiW, kpiH) };
            _kpiLech = new KpiCard("Dòng lệch") { Bounds = new Rectangle(L + (kpiW + kpiGap) * 2, kpiY, kpiW, kpiH) };
            _kpiThieuLyDo = new KpiCard("Thiếu lý do") { Bounds = new Rectangle(L + (kpiW + kpiGap) * 3, kpiY, W - (kpiW + kpiGap) * 3, kpiH) };
            Body.Controls.AddRange(new Control[] { _kpiDaDem, _kpiKhop, _kpiLech, _kpiThieuLyDo });

            // 3. Bảng kiểm kê bo góc
            var gridBox = new RoundedPanel
            {
                Bounds = new Rectangle(L, 168, W, 272),
                Radius = 10,
                FillColor = Color.White,
                BorderColor = ThemeManager.Line,
                Padding = new Padding(1, 1, 1, 6)
            };
            _grid.Dock = DockStyle.Fill;
            gridBox.Controls.Add(_grid);
            Body.Controls.Add(gridBox);
            DungLuoi();

            // 4. Dòng hướng dẫn
            Hint(Body, "Chọn nguyên liệu và nhập số đếm được, hoặc bấm \"Thêm tất cả nguyên liệu\" rồi nhập cột Thực tế cho các món đã đếm (dòng trống sẽ bỏ qua khi lưu).", L, 450, W);

            // 5. Ghi chú chung
            var lblGhiChu = new Panel { Bounds = new Rectangle(L, 478, W, 20), BackColor = Color.White };
            lblGhiChu.Paint += (s, e) =>
            {
                using (var fB = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold))
                using (var fR = new Font(ThemeManager.FontFamily, 8.5F))
                {
                    const string head = "Ghi chú chung";
                    var sz = TextRenderer.MeasureText(e.Graphics, head, fB, Size.Empty, TF);
                    TextRenderer.DrawText(e.Graphics, head, fB, new Point(0, 1), ThemeManager.Ink, TF);
                    TextRenderer.DrawText(e.Graphics, " — dùng làm lý do cho dòng lệch không có lý do riêng", fR,
                        new Point(sz.Width + 2, 2), ThemeManager.Muted, TF);
                }
            };
            Body.Controls.Add(lblGhiChu);

            _txtGhiChu.Font = new Font(ThemeManager.FontFamily, 9.5F);
            _txtGhiChu.SetBounds(L, 506, W, 25);
            UiStyler.SetPlaceholder(_txtGhiChu, "Ví dụ: Kiểm kê cuối tháng 11, hao hụt khi sơ chế");
            _txtGhiChu.TextChanged += (s, e) => CapNhatTong();
            Body.Controls.Add(_txtGhiChu);

            // 6. Các nút chân trang (chỉ chữ, không icon)
            ButtonSkin.HideIcon(PrimaryButton);
            PageKit.FitButton(PrimaryButton, 128);
            PageKit.FitButton(CancelBtn, 84);

            var btnXoa = AddLeftButton("Xóa dòng đã chọn", ButtonSkin.Kind.Secondary);
            btnXoa.ForeColor = ThemeManager.Red;
            btnXoa.FlatAppearance.BorderColor = DangerBorder;
            ButtonSkin.HideIcon(btnXoa);
            PageKit.FitButton(btnXoa, 144);
            btnXoa.Click += (s, e) => { if (_grid.CurrentRow?.DataBoundItem is Dong d) _dong.Remove(d); };

            // Nạp danh sách nguyên liệu
            _cboNguyenLieu.Format += (s, e) =>
            {
                if (e.ListItem is TonKhoDto t) e.Value = $"{t.TenNguyenLieu} · sổ: {DonViTinhHelper.HienThi(t.SoLuongTon)} {t.DonViTinh}";
            };
            _cboNguyenLieu.SelectedIndexChanged += (s, e) =>
            {
                if (!(_cboNguyenLieu.SelectedItem is TonKhoDto t)) return;
                DonViTinhUiHelper.CauHinhO(_numThucTe, t.DonViTinh);   // kg, lít...: 2 số lẻ; đơn vị đếm: số nguyên
                _numThucTe.Value = Math.Min(_numThucTe.Maximum, Math.Max(0, t.SoLuongTon));
            };
            _cboNguyenLieu.DataSource = _tonKho;
            UiStyler.EnableAutoComplete(_cboNguyenLieu);
            var chon = _tonKho.FirstOrDefault(x => x.MaNguyenLieu == maNguyenLieuChon);
            if (chon != null) _cboNguyenLieu.SelectedItem = chon;

            btnThem.Click += (s, e) => ThemDong(_cboNguyenLieu.SelectedItem as TonKhoDto, _numThucTe.Value, true);
            btnTatCa.Click += (s, e) =>
            {
                // Để trống Thực tế (null = Chưa đếm), không tự điền bằng tồn sổ
                foreach (var t in _tonKho) ThemDong(t, null, false);
            };
            _numThucTe.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { ThemDong(_cboNguyenLieu.SelectedItem as TonKhoDto, _numThucTe.Value, true); e.SuppressKeyPress = true; }
            };
            PrimaryButton.Click += async (s, e) => await LuuAsync();
            _dong.ListChanged += (s, e) => CapNhatTong();
            CapNhatTong();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.Cancel || DialogResult == DialogResult.OK) return;
            _grid.EndEdit();
            if (_dong.Any(d => d.DaDem) && !Notify.Confirm(this, "Bạn đang có số liệu kiểm kê chưa lưu. Đóng hộp thoại và bỏ các thay đổi?", "Đóng kiểm kê"))
                e.Cancel = true;
        }

        private static void AddRequiredLabel(Control parent, string text, int x, int y)
        {
            var p = new Panel { Location = new Point(x, y), Size = new Size(220, 18), BackColor = Color.Transparent };
            p.Paint += (s, e) =>
            {
                using (var f = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold))
                {
                    var sz = TextRenderer.MeasureText(e.Graphics, text, f, Size.Empty, TF);
                    TextRenderer.DrawText(e.Graphics, text, f, new Point(0, 0), ThemeManager.Ink2, TF);
                    TextRenderer.DrawText(e.Graphics, " *", f, new Point(sz.Width, 0), ThemeManager.Red, TF);
                }
            };
            parent.Controls.Add(p);
        }

        private void DungLuoi()
        {
            _grid.AutoGenerateColumns = false;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.AllowUserToResizeColumns = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.EditMode = DataGridViewEditMode.EditOnEnter;

            // Gắn CellPainting trước StyleGrid để ưu tiên vẽ header 2 dòng, ô nhập bo góc và pill tình trạng
            _grid.CellPainting += OnGridCellPainting;
            UiStyler.StyleGrid(_grid);
            _grid.ColumnHeadersHeight = 46;
            _grid.RowTemplate.Height = 46;
            _grid.DefaultCellStyle.SelectionBackColor = RowSelBg;
            _grid.DefaultCellStyle.SelectionForeColor = ThemeManager.Ink;
            _grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = RowSelBg;
            _grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = ThemeManager.Ink;

            var left = DataGridViewContentAlignment.MiddleLeft;
            var center = DataGridViewContentAlignment.MiddleCenter;
            var right = DataGridViewContentAlignment.MiddleRight;

            _grid.Columns.Add(Col("colStt", "#", 5, center, true));
            _grid.Columns.Add(Col("colTen", "Nguyên liệu", 22, left, true, "TenNguyenLieu"));
            _grid.Columns.Add(Col("colDvt", "ĐVT", 7, center, true, "DonViTinh"));
            _grid.Columns.Add(Col("colTheoSo", "Theo sổ", 10, right, true, "TonTheoSo", "#,##0.00"));
            var colThucTe = Col("colThucTe", "Thực tế", 13, right, false, "TonThucTe", "#,##0.00");
            colThucTe.DefaultCellStyle.NullValue = "";
            _grid.Columns.Add(colThucTe);
            _grid.Columns.Add(Col("colChenhLech", "Chênh lệch", 11, right, true, "ChenhLech"));
            _grid.Columns.Add(Col("colTinhTrang", "Tình trạng", 11, center, true));
            _grid.Columns.Add(Col("colLyDo", "Lý do riêng", 21, left, false, "LyDo"));

            _grid.DataSource = _dong;

            // Chỉ cho phép nhập Lý do riêng khi dòng đã đếm và có chênh lệch
            _grid.CellBeginEdit += (s, e) =>
            {
                if (e.RowIndex < 0 || _grid.Columns[e.ColumnIndex].Name != "colLyDo") return;
                if (_grid.Rows[e.RowIndex].DataBoundItem is Dong d && !d.CoLech) e.Cancel = true;
            };
            // Cho phép xóa trắng ô Thực tế để đưa dòng về trạng thái "Chưa đếm" (null)
            _grid.CellParsing += (s, e) =>
            {
                if (e.RowIndex < 0 || _grid.Columns[e.ColumnIndex].Name != "colThucTe") return;
                var raw = Convert.ToString(e.Value)?.Trim();
                if (string.IsNullOrEmpty(raw))
                {
                    e.Value = null;
                    e.ParsingApplied = true;
                }
                else if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.CurrentCulture, out var val)
                      || decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out val))
                {
                    e.Value = val;
                    e.ParsingApplied = true;
                }
            };
            // Ô Theo sổ / Thực tế: định dạng theo đơn vị (cả khi đang sửa ô)
            _grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || !(e.Value is decimal v) || !(_grid.Rows[e.RowIndex].DataBoundItem is Dong d)) return;
                var ten = _grid.Columns[e.ColumnIndex].Name;
                if (ten != "colTheoSo" && ten != "colThucTe") return;
                e.Value = DonViTinhHelper.HienThi(v);
                e.FormattingApplied = true;
            };
            _grid.EditingControlShowing += (s, e) =>
            {
                if (e.Control is TextBox tb)
                {
                    tb.BackColor = Color.White;
                    tb.ForeColor = ThemeManager.Ink;
                    tb.Font = new Font(ThemeManager.FontFamily, 9.5F, _grid.CurrentCell?.OwningColumn.Name == "colThucTe" ? FontStyle.Bold : FontStyle.Regular);
                }
            };
            _grid.CellEndEdit += (s, e) => { _grid.InvalidateRow(e.RowIndex); CapNhatTong(); };
            _grid.DataError += (s, e) =>
            {
                e.ThrowException = false;
                Notify.Warn(this, "Tồn thực tế không hợp lệ, vui lòng nhập số >= 0 (tối đa 2 chữ số thập phân) hoặc để trống.");
            };
        }

        private static DataGridViewTextBoxColumn Col(string name, string header, float weight, DataGridViewContentAlignment align, bool readOnly, string prop = null, string format = null)
        {
            var c = new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                FillWeight = weight,
                ReadOnly = readOnly,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                MinimumWidth = 36
            };
            if (prop != null) c.DataPropertyName = prop;
            if (format != null) c.DefaultCellStyle.Format = format;
            c.DefaultCellStyle.Alignment = align;
            c.HeaderCell.Style.Alignment = align;
            return c;
        }

        private void OnGridCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0) return;
            string col = _grid.Columns[e.ColumnIndex].Name;

            // Header
            if (e.RowIndex == -1)
            {
                var r = e.CellBounds;
                bool isEditCol = col == "colThucTe" || col == "colLyDo";
                using (var br = new SolidBrush(isEditCol ? EditHeaderBg : ThemeManager.Surface2))
                    e.Graphics.FillRectangle(br, r);
                using (var pen = new Pen(ThemeManager.Line))
                    e.Graphics.DrawLine(pen, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1);

                var al = _grid.Columns[e.ColumnIndex].HeaderCell.Style.Alignment;
                var alignFlag = AlignFlag(al);
                var tr = new Rectangle(r.X + 10, r.Y, Math.Max(0, r.Width - 20), r.Height);

                if (isEditCol)
                {
                    string title = col == "colThucTe" ? "THỰC TẾ" : "LÝ DO RIÊNG";
                    string sub = col == "colThucTe" ? "Nhập số đếm" : "Bỏ trống = dùng ghi chú chung";
                    using (var fT = new Font(ThemeManager.FontFamily, 8F, FontStyle.Bold))
                    using (var fS = new Font(ThemeManager.FontFamily, 7.5F))
                    {
                        TextRenderer.DrawText(e.Graphics, title, fT, new Rectangle(tr.X, r.Y + 7, tr.Width, 16), ThemeManager.Primary, TF | alignFlag | TextFormatFlags.EndEllipsis);
                        TextRenderer.DrawText(e.Graphics, sub, fS, new Rectangle(tr.X, r.Y + 23, tr.Width, 16), ThemeManager.Primary, TF | alignFlag | TextFormatFlags.EndEllipsis);
                    }
                }
                else
                {
                    string title = (_grid.Columns[e.ColumnIndex].HeaderText ?? "").ToUpper();
                    using (var f = new Font(ThemeManager.FontFamily, 7.5F, FontStyle.Bold))
                        TextRenderer.DrawText(e.Graphics, title, f, tr, ThemeManager.Muted, TF | alignFlag | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
                e.Handled = true;
                return;
            }

            if (e.RowIndex < 0 || !(_grid.Rows[e.RowIndex].DataBoundItem is Dong d)) return;

            var b = e.CellBounds;
            bool sel = (e.State & DataGridViewElementStates.Selected) != 0;
            Color bg = sel ? RowSelBg : Color.White;
            using (var br = new SolidBrush(bg)) e.Graphics.FillRectangle(br, b);
            using (var pen = new Pen(ThemeManager.Line)) e.Graphics.DrawLine(pen, b.Left, b.Bottom - 1, b.Right, b.Bottom - 1);

            // Thanh nhấn cam bên trái cho dòng đang chọn
            if (sel && e.ColumnIndex == 0)
            {
                using (var br = new SolidBrush(ThemeManager.Primary))
                    e.Graphics.FillRectangle(br, b.Left, b.Top, 3, b.Height);
            }

            var padRect = new Rectangle(b.X + 10, b.Y, Math.Max(0, b.Width - 20), b.Height);

            if (col == "colStt")
            {
                using (var f = new Font(ThemeManager.FontFamily, 9F))
                    TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), f, b, ThemeManager.Muted, TF | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            else if (col == "colTen")
            {
                using (var f = new Font("Segoe UI Semibold", 9.5F))
                    TextRenderer.DrawText(e.Graphics, d.TenNguyenLieu ?? "", f, padRect, d.DaDem ? ThemeManager.Ink : ThemeManager.Ink2, TF | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            else if (col == "colDvt")
            {
                using (var f = new Font(ThemeManager.FontFamily, 9F))
                    TextRenderer.DrawText(e.Graphics, d.DonViTinh ?? "", f, b, ThemeManager.Ink2, TF | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            else if (col == "colTheoSo")
            {
                using (var f = new Font(ThemeManager.FontFamily, 9.5F))
                    TextRenderer.DrawText(e.Graphics, DonViTinhHelper.HienThi(d.TonTheoSo), f, padRect, ThemeManager.Ink2, TF | TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
            else if (col == "colThucTe")
            {
                var box = new Rectangle(b.X + 8, b.Y + 7, Math.Max(20, b.Width - 16), b.Height - 14);
                DrawInputBox(e.Graphics, box, sel);
                var inner = new Rectangle(box.X + 8, box.Y, Math.Max(0, box.Width - 16), box.Height);
                if (d.TonThucTe.HasValue)
                {
                    using (var f = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold))
                        TextRenderer.DrawText(e.Graphics, DonViTinhHelper.HienThi(d.TonThucTe.Value), f, inner, ThemeManager.Ink, TF | TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
                else
                {
                    using (var f = new Font(ThemeManager.FontFamily, 8.5F))
                        TextRenderer.DrawText(e.Graphics, "Nhập số...", f, inner, ThemeManager.Muted, TF | TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
            }
            else if (col == "colChenhLech")
            {
                if (!d.ChenhLech.HasValue)
                {
                    using (var f = new Font(ThemeManager.FontFamily, 9.5F))
                        TextRenderer.DrawText(e.Graphics, "—", f, padRect, ThemeManager.Muted, TF | TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
                else
                {
                    decimal cl = d.ChenhLech.Value;
                    Color fc = cl < 0 ? ThemeManager.Red : cl > 0 ? ThemeManager.Green : ThemeManager.Muted;
                    string txt = DonViTinhHelper.HienThiCoDau(cl);
                    using (var f = new Font(ThemeManager.FontFamily, 9.5F, cl == 0 ? FontStyle.Regular : FontStyle.Bold))
                        TextRenderer.DrawText(e.Graphics, txt, f, padRect, fc, TF | TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
            }
            else if (col == "colTinhTrang")
            {
                string label; Color fg, pbg;
                if (!d.DaDem) { label = "Chưa đếm"; fg = ThemeManager.Muted; pbg = NeutralPillBg; }
                else if (d.ChenhLech < 0) { label = "Thiếu"; fg = ThemeManager.Red; pbg = ThemeManager.RedSoft; }
                else if (d.ChenhLech > 0) { label = "Dư"; fg = BlueInk; pbg = BlueSoft; }
                else { label = "Khớp"; fg = ThemeManager.Green; pbg = ThemeManager.GreenSoft; }

                using (var f = new Font(ThemeManager.FontFamily, 8F, FontStyle.Bold))
                {
                    var ts = TextRenderer.MeasureText(e.Graphics, label, f, Size.Empty, TF);
                    int pw = Math.Min(b.Width - 10, ts.Width + 16), ph = 22;
                    var pr = new Rectangle(b.X + (b.Width - pw) / 2, b.Y + (b.Height - ph) / 2, pw, ph);
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var path = SkinUtil.Round(pr, ph / 2f))
                    using (var br = new SolidBrush(pbg)) e.Graphics.FillPath(br, path);
                    TextRenderer.DrawText(e.Graphics, label, f, pr, fg, TF | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
            else if (col == "colLyDo")
            {
                if (!d.CoLech)
                {
                    using (var f = new Font(ThemeManager.FontFamily, 9F))
                        TextRenderer.DrawText(e.Graphics, "—", f, new Rectangle(b.X + 18, b.Y, Math.Max(0, b.Width - 26), b.Height),
                            ThemeManager.Muted, TF | TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
                }
                else
                {
                    var box = new Rectangle(b.X + 8, b.Y + 7, Math.Max(20, b.Width - 16), b.Height - 14);
                    DrawInputBox(e.Graphics, box, sel);
                    bool empty = string.IsNullOrWhiteSpace(d.LyDo);
                    string txt = empty ? "Nhập lý do..." : d.LyDo;
                    Color fc = empty ? ThemeManager.Muted : ThemeManager.Ink;
                    using (var f = new Font(ThemeManager.FontFamily, 9F))
                        TextRenderer.DrawText(e.Graphics, txt, f,
                            new Rectangle(box.X + 10, box.Y, Math.Max(0, box.Width - 18), box.Height),
                            fc, TF | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }

            e.Handled = true;
        }

        private static void DrawInputBox(Graphics g, Rectangle r, bool activeRow)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = SkinUtil.Round(new RectangleF(r.X + 0.5f, r.Y + 0.5f, r.Width - 1f, r.Height - 1f), 6f))
            {
                using (var br = new SolidBrush(Color.White)) g.FillPath(br, path);
                using (var pen = new Pen(activeRow ? Color.FromArgb(228, 212, 196) : ThemeManager.Line)) g.DrawPath(pen, path);
            }
        }

        private static TextFormatFlags AlignFlag(DataGridViewContentAlignment a)
        {
            if (a == DataGridViewContentAlignment.MiddleRight || a == DataGridViewContentAlignment.TopRight || a == DataGridViewContentAlignment.BottomRight)
                return TextFormatFlags.Right;
            if (a == DataGridViewContentAlignment.MiddleCenter || a == DataGridViewContentAlignment.TopCenter || a == DataGridViewContentAlignment.BottomCenter)
                return TextFormatFlags.HorizontalCenter;
            return TextFormatFlags.Left;
        }

        private void ThemDong(TonKhoDto nl, decimal? thucTe, bool baoTrung)
        {
            if (nl == null) { Notify.Warn(this, "Vui lòng chọn nguyên liệu."); return; }
            var co = _dong.FirstOrDefault(d => d.MaNguyenLieu == nl.MaNguyenLieu);
            if (co != null)
            {
                if (!baoTrung) return;   // "Thêm tất cả": giữ nguyên dòng đã có
                co.TonThucTe = thucTe;
                _dong.ResetItem(_dong.IndexOf(co));
                return;
            }
            _dong.Add(new Dong
            {
                MaNguyenLieu = nl.MaNguyenLieu,
                TenNguyenLieu = nl.TenNguyenLieu,
                DonViTinh = nl.DonViTinh,
                TonTheoSo = nl.SoLuongTon,
                TonThucTe = thucTe
            });
        }

        private void CapNhatTong()
        {
            int tong = _dong.Count;
            int daDem = _dong.Count(d => d.DaDem);
            int lech = _dong.Count(d => d.CoLech);
            int khop = daDem - lech;
            bool coGhiChuChung = !string.IsNullOrWhiteSpace(_txtGhiChu.Text);
            int thieuLyDo = coGhiChuChung ? 0 : _dong.Count(d => d.CoLech && string.IsNullOrWhiteSpace(d.LyDo));

            _kpiDaDem.SetText(tong == 0 ? "0" : $"{daDem}/{tong}", daDem > 0 ? ThemeManager.Ink : ThemeManager.Muted, Color.White, ThemeManager.Line);
            _kpiKhop.SetText(khop.ToString(), khop > 0 ? ThemeManager.Green : ThemeManager.Muted, Color.White, ThemeManager.Line);
            _kpiLech.SetText(lech.ToString(), lech > 0 ? ThemeManager.Red : ThemeManager.Muted,
                lech > 0 ? ThemeManager.RedSoft : Color.White,
                lech > 0 ? DangerBorder : ThemeManager.Line);
            _kpiThieuLyDo.SetText(thieuLyDo.ToString(), thieuLyDo > 0 ? ThemeManager.Primary : ThemeManager.Muted, Color.White, ThemeManager.Line);
        }

        private async System.Threading.Tasks.Task LuuAsync()
        {
            _grid.EndEdit();
            if (_dong.Count == 0) { Notify.Warn(this, "Phiếu kiểm kê chưa có nguyên liệu nào."); return; }

            var daDem = _dong.Where(d => d.DaDem).ToList();
            if (daDem.Count == 0)
            {
                Notify.Warn(this, "Chưa có dòng nào được nhập số tồn thực tế. Vui lòng nhập cột Thực tế cho các nguyên liệu đã đếm.");
                return;
            }

            var ghiChu = _txtGhiChu.Text.Trim();
            foreach (var d in daDem)
            {
                var tt = d.TonThucTe.Value;
                if (tt < 0 || decimal.Round(tt, 2) != tt)
                {
                    Notify.Warn(this, $"Tồn thực tế của '{d.TenNguyenLieu}' phải >= 0 và tối đa 2 chữ số thập phân.");
                    return;
                }
                if (!DonViTinhHelper.ChoPhepSoLe(d.DonViTinh) && decimal.Truncate(tt) != tt)
                {
                    Notify.Warn(this, $"'{d.TenNguyenLieu}' tính theo {d.DonViTinh}, tồn thực tế phải là số nguyên.");
                    return;
                }
                if (d.CoLech && string.IsNullOrWhiteSpace(d.LyDo) && ghiChu.Length == 0)
                {
                    Notify.Warn(this, $"'{d.TenNguyenLieu}' lệch {DonViTinhHelper.HienThiCoDau(d.ChenhLech.Value)} {d.DonViTinh} so với sổ. Vui lòng nhập lý do riêng hoặc ghi chú chung.");
                    return;
                }
            }

            int chuaDem = _dong.Count - daDem.Count;
            var lech = daDem.Where(d => d.CoLech).ToList();
            var tomTat = lech.Count == 0
                ? $"Đã đếm {daDem.Count} nguyên liệu và đều khớp sổ, sổ kho không thay đổi."
                : string.Join("\n", lech.Take(15).Select(d => $"•  {d.TenNguyenLieu}: {DonViTinhHelper.HienThiCoDau(d.ChenhLech.Value)} {d.DonViTinh}"))
                  + (lech.Count > 15 ? $"\n... và {lech.Count - 15} dòng khác" : "");
            if (chuaDem > 0) tomTat += $"\n\n(Bỏ qua {chuaDem} dòng chưa đếm.)";
            if (!Notify.Confirm(this, "Điều chỉnh tồn kho theo kiểm kê:\n\n" + tomTat + "\n\nTiếp tục?", "Xác nhận kiểm kê")) return;

            SetBusy(true, "Đang lưu...");
            try
            {
                var (ok, msg) = await _khoService.KiemKeAsync(new KiemKeRequestDto
                {
                    MaNhanVien = UserSession.CurrentUserId ?? UserSession.CurrentUsername,
                    GhiChu = ghiChu.Length == 0 ? null : ghiChu,
                    ChiTiet = daDem.Select(d => new KiemKeItemDto
                    {
                        MaNguyenLieu = d.MaNguyenLieu,
                        TonThucTe = d.TonThucTe.Value,
                        LyDo = string.IsNullOrWhiteSpace(d.LyDo) ? null : d.LyDo.Trim()
                    }).ToList()
                });
                if (ok)
                {
                    Notify.Success(this, msg);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    Notify.Error(this, msg);
                }
            }
            finally
            {
                if (!IsDisposed) SetBusy(false);
            }
        }

        /// <summary>Thẻ chỉ số nhỏ nằm ngang: tên chỉ số bên trái, giá trị in đậm bên phải.</summary>
        private class KpiCard : Control
        {
            private readonly string _caption;
            private string _text = "0";
            private Color _valueColor = ThemeManager.Ink;
            private Color _fill = Color.White;
            private Color _border = ThemeManager.Line;

            public KpiCard(string caption)
            {
                _caption = caption;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            }

            public void SetText(string text, Color valueColor, Color fill, Color border)
            {
                _text = text ?? "0";
                _valueColor = valueColor;
                _fill = fill;
                _border = border;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.Clear(Parent?.BackColor ?? Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rc = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
                using (var path = SkinUtil.Round(rc, 10))
                {
                    using (var br = new SolidBrush(_fill)) g.FillPath(br, path);
                    using (var pen = new Pen(_border)) g.DrawPath(pen, path);
                }
                var inner = new Rectangle(16, 0, Math.Max(10, Width - 32), Height);
                using (var fCap = new Font(ThemeManager.FontFamily, 9F))
                    TextRenderer.DrawText(g, _caption, fCap, inner, ThemeManager.Muted, TF | TextFormatFlags.VerticalCenter);
                using (var fVal = new Font(ThemeManager.FontFamily, 12.5F, FontStyle.Bold))
                    TextRenderer.DrawText(g, _text, fVal, inner, _valueColor, TF | TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
