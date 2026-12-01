using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Helpers;

namespace RestaurantCRM.AdminApp.Controls
{
    /// <summary>Một dòng mặt hàng trong khung chi tiết (món ăn / nguyên liệu).</summary>
    public class DetailItem
    {
        public string Name;
        public string Code;
        public string Qty;
        public string Amount;
    }

    /// <summary>
    /// Khung chi tiết đặt bên phải danh sách (dùng với ListPageSpec.SidePanel):
    ///   ┌ #MÃ   [pill]        [Chi tiết ↗] ┐  tiêu đề mảnh
    ///   │ Món ăn / Nguyên liệu (n)         │
    ///   │ lưới mặt hàng (vùng chính)       │
    ///   │ Tiền món · Voucher · TỔNG        │
    ///   └──────────────────────────────────┘
    /// </summary>
    public class DetailSidePanel : Panel
    {
        private const TextFormatFlags F = TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;

        private readonly Panel _title = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.White };
        private readonly Panel _info = new Panel { Dock = DockStyle.Top, Height = 0, BackColor = Color.White, Visible = false };   // dòng thông tin dưới tiêu đề (tùy chọn)
        private readonly Label _itemsCaption = new Label { Dock = DockStyle.Top, Height = 30, UseMnemonic = false, TextAlign = ContentAlignment.MiddleLeft };
        private readonly DataGridView _grid = new DataGridView();
        private readonly Panel _totals = new Panel { Dock = DockStyle.Bottom, BackColor = Color.White };
        private readonly Label _empty = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, UseMnemonic = false };
        private readonly Label _gridEmpty = new Label { TextAlign = ContentAlignment.MiddleCenter, UseMnemonic = false, Visible = false };
        private readonly List<Button> _buttons = new List<Button>();   // xếp từ phải sang trái theo thứ tự gắn

        // Dữ liệu Hiển thị
        private string _code, _pillText;
        private Color _pillFore, _pillBack;
        private bool _autoPill = true;
        private List<KeyValuePair<string, string>> _totalLines = new List<KeyValuePair<string, string>>();
        private string _totalCaption, _totalValue;
        private List<KeyValuePair<string, string>> _infoLines = new List<KeyValuePair<string, string>>();
        // Bố cục từng dòng thông tin: giá trị dài tự xuống dòng (tối đa InfoMaxLines), quá nữa thì "…" + rê chuột xem đủ
        private const int InfoRowH = 20, InfoMaxLines = 3;
        private readonly List<Rectangle> _infoRows = new List<Rectangle>();
        private readonly List<bool> _infoCut = new List<bool>();
        private readonly ToolTip _infoTip = new ToolTip { AutoPopDelay = 30000, InitialDelay = 300, ReshowDelay = 100 };
        private int _infoTipRow = -1;
        private bool _layingInfo;

        public DetailSidePanel(string emptyText, string nameHeader, string qtyHeader, string amountHeader)
        {
            Width = 320;
            BackColor = Color.White;
            SkinUtil.EnableDoubleBuffer(_title);
            SkinUtil.EnableDoubleBuffer(_totals);
            _title.Paint += PaintTitle;
            _title.Resize += (s, e) => LayoutButton();
            SkinUtil.EnableDoubleBuffer(_info);
            _info.Paint += PaintInfo;
            _info.Resize += (s, e) => { LayoutInfo(); _info.Invalidate(); };
            _info.MouseMove += InfoMouseMove;
            _info.MouseLeave += (s, e) => { _infoTipRow = -1; _infoTip.Hide(_info); };
            _totals.Paint += PaintTotals;
            _totals.Resize += (s, e) => _totals.Invalidate();

            _itemsCaption.Font = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold);
            _itemsCaption.ForeColor = ThemeManager.Ink;
            _itemsCaption.BackColor = Color.White;

            var g = _grid;
            g.Dock = DockStyle.Fill;
            g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false; g.AllowUserToResizeRows = false; g.AllowUserToResizeColumns = false;
            g.ReadOnly = true; g.MultiSelect = false; g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.ScrollBars = ScrollBars.Vertical;
            UiStyler.StyleGrid(g);
            g.RowTemplate.Height = 44;
            var colName = Col("Name", nameHeader, 52, DataGridViewContentAlignment.MiddleLeft, 110, new Padding(8, 0, 4, 0));
            var colQty = Col("Qty", qtyHeader, 21, DataGridViewContentAlignment.MiddleCenter, 58, new Padding(4, 0, 4, 0));
            var colAmt = Col("Amount", amountHeader, 27, DataGridViewContentAlignment.MiddleRight, 82, new Padding(4, 0, 8, 0));
            g.Columns.Add(colName);
            g.Columns.Add(colQty);
            g.Columns.Add(colAmt);
            g.Columns["Qty"].DefaultCellStyle.Font = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold);
            g.Columns["Amount"].DefaultCellStyle.Font = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold);
            g.Columns["Amount"].DefaultCellStyle.ForeColor = ThemeManager.Ink;
            g.CellPainting += PaintNameWithCode;
            // Khung chỉ để xem: không giữ dòng chọn tô màu
            g.SelectionChanged += (s, e) => { if (g.SelectedRows.Count > 0) g.ClearSelection(); };

            _gridEmpty.ForeColor = ThemeManager.Muted;
            _gridEmpty.BackColor = Color.White;
            _gridEmpty.Font = new Font(ThemeManager.FontFamily, 9F);
            g.Controls.Add(_gridEmpty);
            g.Resize += (s, e) => _gridEmpty.SetBounds(0, g.ColumnHeadersHeight, g.Width, Math.Max(40, g.Height - g.ColumnHeadersHeight));

            _empty.Text = emptyText;
            _empty.Font = new Font(ThemeManager.FontFamily, 9.5F);
            _empty.ForeColor = ThemeManager.Muted;
            _empty.BackColor = Color.White;

            // Thứ tự Dock: Fill (lưới) thêm trước, các khối Top/Bottom thêm sau
            Controls.Add(_grid);
            Controls.Add(_itemsCaption);
            Controls.Add(_info);
            Controls.Add(_title);
            Controls.Add(_totals);
            Controls.Add(_empty);
            _grid.BringToFront();

            ShowEmpty();
        }

        private static DataGridViewTextBoxColumn Col(string name, string header, float weight, DataGridViewContentAlignment align, int minWidth, Padding pad)
        {
            var c = new DataGridViewTextBoxColumn { Name = name, HeaderText = header, FillWeight = weight, SortMode = DataGridViewColumnSortMode.NotSortable, MinimumWidth = minWidth };
            c.DefaultCellStyle.Alignment = align;
            c.DefaultCellStyle.Padding = pad;
            c.HeaderCell.Style.Alignment = align;
            c.HeaderCell.Style.Padding = pad;
            return c;
        }

        /// <summary>Gắn nút "Chi tiết" (nút có sẵn của form, giữ nguyên sự kiện Click) vào góc phải dòng tiêu đề.</summary>
        public void AttachButton(Button button, string text)
        {
            if (!_buttons.Contains(button)) _buttons.Add(button);
            button.Parent?.Controls.Remove(button);
            button.Text = text;
            button.Anchor = AnchorStyles.None;
            button.Margin = new Padding(0);
            ButtonSkin.SetKind(button, ButtonSkin.Kind.Secondary);
            PageKit.FitButton(button, 96);
            _title.Controls.Add(button);
            button.SizeChanged += (s, e) => LayoutButton();
            LayoutButton();
            button.Visible = _code != null;
        }

        private void LayoutButton()
        {
            int x = _title.ClientSize.Width;
            foreach (var b in _buttons)
            {
                x -= b.Width;
                b.Location = new Point(x, Math.Max(0, (_title.Height - 8 - b.Height) / 2));
                x -= 6;
            }
            _title.Invalidate();
        }

        // ── Trạng thái hiển thị ─────────────────────────────────────────

        public void ShowEmpty()
        {
            _code = null;
            _infoLines = new List<KeyValuePair<string, string>>();
            SetContentVisible(false);
            foreach (var b in _buttons) b.Visible = false;
        }

        /// <summary>Trống: chỉ hiện dòng hướng dẫn. Có dữ liệu: hiện các khối nội dung.</summary>
        private void SetContentVisible(bool visible)
        {
            SuspendLayout();
            _title.Visible = _itemsCaption.Visible = _grid.Visible = _totals.Visible = visible;
            _info.Visible = visible && _infoLines.Count > 0;
            _empty.Visible = !visible;
            ResumeLayout(true);
        }

        public void ShowLoading(string code)
        {
            SetHeader(code, null);
            SetInfo(null);
            _itemsCaption.Text = "Đang tải...";
            _grid.Rows.Clear();
            _gridEmpty.Visible = false;
            _totalLines = new List<KeyValuePair<string, string>>();
            _totalCaption = _totalValue = null;
            _title.Invalidate();
            _totals.Invalidate();
        }

        /// <summary>Mã chứng từ + pill trạng thái (màu tự nhận diện theo chữ).</summary>
        public void SetHeader(string code, string status)
        {
            _code = code ?? "—";
            _pillText = status;
            _autoPill = true;
            if (_empty.Visible) SetContentVisible(true);
            foreach (var b in _buttons) b.Visible = true;
            _title.Invalidate();
        }

        /// <summary>Mã chứng từ + pill màu cố định.</summary>
        public void SetHeader(string code, string pill, Color fore, Color back)
        {
            SetHeader(code, pill);
            _autoPill = false;
            _pillFore = fore; _pillBack = back;
        }

        public void SetItems(string caption, IList<DetailItem> items, string emptyText)
        {
            _itemsCaption.Text = caption;
            _grid.Rows.Clear();
            foreach (var it in items)
            {
                int i = _grid.Rows.Add(it.Name, it.Qty, it.Amount);
                _grid.Rows[i].Cells[0].Tag = it.Code;
            }
            _grid.ClearSelection();
            _gridEmpty.Text = emptyText;
            _gridEmpty.Visible = items.Count == 0;
        }

        /// <summary>Các dòng "Nhãn ..... Giá trị" ngay dưới tiêu đề (null / rỗng: ẩn khối).</summary>
        public void SetInfo(IList<KeyValuePair<string, string>> lines)
        {
            _infoLines = lines != null ? new List<KeyValuePair<string, string>>(lines) : new List<KeyValuePair<string, string>>();
            bool show = _infoLines.Count > 0 && _code != null;
            _infoTipRow = -1;
            _infoTip.Hide(_info);
            LayoutInfo();
            if (_info.Visible != show) _info.Visible = show;
            _info.Invalidate();
        }

        private int InfoCaptionWidth { get { return Math.Min(120, _info.Width * 2 / 5); } }

        /// <summary>Đo chiều cao từng dòng theo bề ngang hiện tại; giá trị dài được xuống dòng.</summary>
        private void LayoutInfo()
        {
            if (_layingInfo) return;
            _layingInfo = true;
            try
            {
                _infoRows.Clear();
                _infoCut.Clear();
                if (_infoLines.Count == 0) { if (_info.Height != 0) _info.Height = 0; return; }
                int w = Math.Max(160, _info.Width);
                int capW = Math.Min(120, w * 2 / 5), valW = w - capW;
                int y = 8;
                using (var fv = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold))
                {
                    int lineH = TextRenderer.MeasureText("Ag", fv, Size.Empty, TextFormatFlags.NoPadding).Height;
                    foreach (var kv in _infoLines)
                    {
                        string v = kv.Value ?? "";
                        int need = TextRenderer.MeasureText(v, fv, new Size(valW, int.MaxValue),
                            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.TextBoxControl).Height;
                        int lines = Math.Max(1, (int)Math.Ceiling(need / (double)lineH));
                        int shown = Math.Min(lines, InfoMaxLines);
                        int h = Math.Max(InfoRowH, shown * lineH + 2);
                        _infoRows.Add(new Rectangle(0, y, w, h));
                        _infoCut.Add(lines > InfoMaxLines);
                        y += h + 2;
                    }
                }
                int total = y + 6;
                if (_info.Height != total) _info.Height = total;
            }
            finally { _layingInfo = false; }
        }

        private void InfoMouseMove(object sender, MouseEventArgs e)
        {
            int row = -1;
            for (int i = 0; i < _infoRows.Count && i < _infoLines.Count; i++)
                if (_infoRows[i].Contains(e.Location)) { row = i; break; }
            if (row == _infoTipRow) return;
            _infoTipRow = row;
            if (row >= 0 && _infoCut[row])
                _infoTip.Show(_infoLines[row].Key + ":\n" + _infoLines[row].Value, _info, e.X + 12, e.Y + 18, 30000);
            else
                _infoTip.Hide(_info);
        }

        public void SetTotals(IList<KeyValuePair<string, string>> lines, string totalCaption, string totalValue)
        {
            _totalLines = new List<KeyValuePair<string, string>>(lines);
            _totalCaption = totalCaption;
            _totalValue = totalValue;
            _totals.Height = 14 + _totalLines.Count * 22 + 38;
            _totals.Invalidate();
        }

        // ── Vẽ ──────────────────────────────────────────────────────────

        private void PaintTitle(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);
            if (_code == null) return;
            int right = _title.Width;
            foreach (var b in _buttons) if (b.Visible) right = Math.Min(right, b.Left - 8);
            int pillW = 0;
            if (!string.IsNullOrEmpty(_pillText))
            {
                string pillLabel = _autoPill ? ThemeManager.CleanStatus(_pillText) : _pillText;
                using (var fPill = new Font(ThemeManager.FontFamily, 8F, FontStyle.Bold))
                    pillW = TextRenderer.MeasureText(g, pillLabel, fPill, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width + 18;
            }
            int x = 0;
            using (var f = new Font(ThemeManager.FontFamily, 12F, FontStyle.Bold))
            {
                var sz = TextRenderer.MeasureText(g, _code, f, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
                int maxCodeW = pillW > 0 ? Math.Max(48, right - pillW - 8) : Math.Max(48, right);
                int w = Math.Min(sz.Width, maxCodeW);
                int top = Math.Max(4, (_title.Height - 6 - sz.Height) / 2);
                TextRenderer.DrawText(g, _code, f, new Rectangle(0, top, w, sz.Height), ThemeManager.Ink, F);
                x = w + 8;
            }
            if (!string.IsNullOrEmpty(_pillText) && x + 28 < right)
            {
                int pillTop = Math.Max(6, (_title.Height - 6 - 22) / 2);
                if (_autoPill) CrmPaint.StatusPill(g, _pillText, x, pillTop, 8F);
                else CrmPaint.Pill(g, _pillText, x, pillTop, _pillFore, _pillBack, 8F);
            }
            using (var p = new Pen(ThemeManager.Line)) g.DrawLine(p, 0, _title.Height - 1, _title.Width, _title.Height - 1);
        }

        private void PaintInfo(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);
            if (_code == null || _infoLines.Count == 0) return;
            int w = _info.Width;
            int capW = InfoCaptionWidth;
            using (var f = new Font(ThemeManager.FontFamily, 9F))
            using (var fv = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold))
            {
                for (int i = 0; i < _infoLines.Count && i < _infoRows.Count; i++)
                {
                    var kv = _infoLines[i];
                    var r = _infoRows[i];
                    bool multi = r.Height > InfoRowH;
                    TextRenderer.DrawText(g, kv.Key, f, new Rectangle(0, r.Y, capW, InfoRowH), ThemeManager.Muted, F | TextFormatFlags.VerticalCenter);
                    var valRect = new Rectangle(capW, r.Y + (multi ? 1 : 0), w - capW, r.Height);
                    if (multi)
                        // Nhiều dòng: căn trái cho dễ đọc, dòng cuối cắt "…" nếu vẫn chưa hết
                        TextRenderer.DrawText(g, kv.Value, fv, valRect, ThemeManager.Ink2,
                            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.TextBoxControl | TextFormatFlags.EndEllipsis);
                    else
                        TextRenderer.DrawText(g, kv.Value, fv, new Rectangle(capW, r.Y, w - capW, InfoRowH), ThemeManager.Ink2, F | TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
            }
            using (var p = new Pen(ThemeManager.Line)) g.DrawLine(p, 0, _info.Height - 1, w, _info.Height - 1);
        }

        private void PaintTotals(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);
            if (_code == null) return;
            int w = _totals.Width;
            using (var p = new Pen(ThemeManager.Line)) g.DrawLine(p, 0, 0, w, 0);
            int y = 10;
            using (var f = new Font(ThemeManager.FontFamily, 9F))
            {
                foreach (var kv in _totalLines)
                {
                    TextRenderer.DrawText(g, kv.Key, f, new Rectangle(0, y, w / 2, 20), ThemeManager.Muted, F | TextFormatFlags.VerticalCenter);
                    TextRenderer.DrawText(g, kv.Value, f, new Rectangle(w / 2, y, w - w / 2, 20), ThemeManager.Ink2, F | TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                    y += 22;
                }
            }
            if (_totalValue == null) return;
            using (var fCap = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold))
            using (var fVal = new Font(ThemeManager.FontFamily, 14F, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, _totalCaption, fCap, new Rectangle(0, y, w / 2, 32), ThemeManager.Ink, F | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, _totalValue, fVal, new Rectangle(w / 3, y, w - w / 3, 32), ThemeManager.Primary, F | TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }

        private static void PaintNameWithCode(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 0) return;
            var grid = (DataGridView)sender;
            string code = grid.Rows[e.RowIndex].Cells[0].Tag as string;
            e.PaintBackground(e.CellBounds, false);
            var b = e.CellBounds;
            int x = b.X + 8, w = b.Width - 12;
            bool hasCode = !string.IsNullOrWhiteSpace(code);
            using (var fName = new Font(ThemeManager.FontFamily, 9F, FontStyle.Bold))
            using (var fCode = new Font(ThemeManager.FontFamily, 7.5F))
            {
                int nameH = fName.Height, codeH = hasCode ? fCode.Height : 0;
                int top = b.Y + (b.Height - nameH - codeH) / 2;
                TextRenderer.DrawText(e.Graphics, Convert.ToString(e.Value), fName, new Rectangle(x, top, w, nameH), ThemeManager.Ink, F);
                if (hasCode)
                    TextRenderer.DrawText(e.Graphics, code, fCode, new Rectangle(x, top + nameH, w, codeH), ThemeManager.Muted, F);
            }
            e.Handled = true;
        }

        // ── Tiện ích ────────────────────────────────────────────────────
        public static KeyValuePair<string, string> Field(string caption, string value) { return new KeyValuePair<string, string>(caption, value); }
        public static string Money(double v) { return v.ToString("#,##0") + " đ"; }
        public static string Money(decimal v) { return v.ToString("#,##0") + " đ"; }
        public static string Or(string s) { return string.IsNullOrWhiteSpace(s) ? "—" : s; }
    }
}
