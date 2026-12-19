using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RestaurantCRM.App.Helpers;

namespace RestaurantCRM.App.Controls
{
    /// <summary>
    /// Lưu trạng thái chọn nhiều mục (OR trong từng nhóm) và chế độ kết hợp VÀ/HOẶC giữa các nhóm lọc.
    /// </summary>
    public sealed class MultiFilterState
    {
        public IReadOnlyDictionary<ComboBox, int[]> Selections { get; private set; }
        public bool IsOrMode { get; private set; }

        public void Update(IReadOnlyDictionary<ComboBox, int[]> selections, bool isOrMode)
        {
            Selections = selections;
            IsOrMode = isOrMode;
        }

        public int[] Indices(ComboBox cb)
        {
            int[] arr;
            return Selections != null && Selections.TryGetValue(cb, out arr) && arr != null ? arr : new int[0];
        }

        public HashSet<string> Texts(ComboBox cb)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (int idx in Indices(cb))
            {
                if (idx > 0 && idx < cb.Items.Count)
                {
                    var text = cb.GetItemText(cb.Items[idx]);
                    if (!string.IsNullOrEmpty(text)) set.Add(text);
                }
            }
            return set;
        }

        /// <summary>Đánh giá các nhóm lọc theo chế độ VÀ (tất cả nhóm đang bật) hoặc HOẶC (bất kỳ nhóm đang bật nào).</summary>
        public bool MatchesGroups(params (bool Active, bool Matched)[] groups)
        {
            bool anyActive = false;
            foreach (var g in groups)
            {
                if (!g.Active) continue;
                anyActive = true;
                if (IsOrMode) { if (g.Matched) return true; }
                else { if (!g.Matched) return false; }
            }
            return !anyActive || !IsOrMode;
        }
    }

    // ───────────────────────────────────────────────────────────────────────
    //  CHIP LỌC (thay giao diện ComboBox, ComboBox gốc vẫn giữ dữ liệu & sự kiện)
    // ───────────────────────────────────────────────────────────────────────
    public class ComboChip : Control
    {
        private static readonly ToolTip SharedTip = new ToolTip();
        private readonly ComboBox _cb;
        private readonly string _caption;
        private readonly HashSet<int> _selectedIndices = new HashSet<int>();
        private bool _hover;
        private bool _compact;
        private bool _autoHide;
        private bool _multiSelect;

        public event EventHandler SelectionChanged;

        public ComboChip(ComboBox cb, string caption)
        {
            _cb = cb;
            _caption = SkinUtil.CleanText((caption ?? "").TrimEnd(':', ' '));
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Height = 38;
            Cursor = Cursors.Hand;
            cb.SelectedIndexChanged += (s, e) => Refit();
            cb.DataSourceChanged += (s, e) =>
            {
                if (_multiSelect && _selectedIndices.Count > 0)
                {
                    _selectedIndices.RemoveWhere(i => i <= 0 || i >= _cb.Items.Count);
                }
                Refit();
            };
            cb.TextChanged += (s, e) => Refit();
            Refit();
        }

        public string Caption { get { return _caption; } }
        public ComboBox Combo { get { return _cb; } }

        /// <summary>Cho phép tick chọn nhiều mục (OR trong cùng nhóm lọc). Mặc định false.</summary>
        public bool MultiSelect
        {
            get { return _multiSelect; }
            set
            {
                _multiSelect = value;
                if (value && _selectedIndices.Count == 0 && _cb.SelectedIndex > 0)
                    _selectedIndices.Add(_cb.SelectedIndex);
                Refit();
            }
        }

        public int[] GetSelectedIndices()
        {
            if (_multiSelect) return _selectedIndices.OrderBy(i => i).ToArray();
            return _cb.SelectedIndex > 0 ? new[] { _cb.SelectedIndex } : new int[0];
        }

        public void ToggleIndex(int idx)
        {
            if (!_multiSelect)
            {
                if (idx >= 0 && idx < _cb.Items.Count) _cb.SelectedIndex = idx;
                Refit();
                SelectionChanged?.Invoke(this, EventArgs.Empty);
                return;
            }
            if (idx <= 0)
            {
                _selectedIndices.Clear();
            }
            else if (idx < _cb.Items.Count)
            {
                if (!_selectedIndices.Add(idx)) _selectedIndices.Remove(idx);
            }
            Refit();
            SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        public void ClearSelection()
        {
            bool changed = IsActive();
            _selectedIndices.Clear();
            if (_cb.Items.Count > 0 && _cb.SelectedIndex != 0) _cb.SelectedIndex = 0;
            Refit();
            if (changed) SelectionChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Chip gọn: cao 30px, chỉ hiện giá trị (nhãn + giá trị đầy đủ đưa vào tooltip).</summary>
        public bool Compact
        {
            get { return _compact; }
            set
            {
                _compact = value;
                Height = value ? 30 : 38;
                Refit();
            }
        }

        /// <summary>Chỉ hiện khi bộ lọc đang bật (đã chọn khác mục đầu).</summary>
        public bool AutoHideWhenInactive
        {
            get { return _autoHide; }
            set { _autoHide = value; Refit(); }
        }

        private int _maxWidth;
        private bool _suppressed;

        /// <summary>Độ rộng tối đa do bố cục đặt (0 = mặc định). Chữ dài sẽ bị cắt "…".</summary>
        public int MaxWidth
        {
            get { return _maxWidth; }
            set { if (_maxWidth != value) { _maxWidth = value; Refit(); } }
        }

        /// <summary>Độ rộng chip cần để hiện đủ chữ (trong giới hạn mặc định).</summary>
        public int NaturalWidth { get; private set; }

        /// <summary>Bố cục thiếu chỗ: tạm ẩn chip dù bộ lọc đang bật (nút "Bộ lọc (n)" vẫn báo số lượng).</summary>
        public bool Suppressed
        {
            get { return _suppressed; }
            set { if (_suppressed != value) { _suppressed = value; Refit(); } }
        }

        public string Current()
        {
            if (_multiSelect)
            {
                if (_selectedIndices.Count == 0)
                    return _cb.Items.Count > 0 ? _cb.GetItemText(_cb.Items[0]) : "Tất cả";
                var ordered = _selectedIndices.Where(i => i > 0 && i < _cb.Items.Count).OrderBy(i => i).ToList();
                if (ordered.Count == 0)
                    return _cb.Items.Count > 0 ? _cb.GetItemText(_cb.Items[0]) : "Tất cả";
                string first = _cb.GetItemText(_cb.Items[ordered[0]]);
                return ordered.Count == 1 ? first : first + " +" + (ordered.Count - 1);
            }
            if (_cb.SelectedIndex >= 0 && _cb.SelectedIndex < _cb.Items.Count) return _cb.GetItemText(_cb.Items[_cb.SelectedIndex]);
            return _cb.Text;
        }

        private string FullTooltipValue()
        {
            if (!_multiSelect || _selectedIndices.Count <= 1) return Current();
            var names = _selectedIndices.Where(i => i > 0 && i < _cb.Items.Count).OrderBy(i => i)
                .Select(i => _cb.GetItemText(_cb.Items[i]));
            return string.Join(" HOẶC ", names);
        }

        public bool IsActive() { return _multiSelect ? _selectedIndices.Count > 0 : _cb.SelectedIndex > 0; }

        public void Refit()
        {
            using (var f1 = new Font(ThemeManager.FontFamily, 8.5F))
            using (var f2 = new Font(ThemeManager.FontFamily, 8.5F, FontStyle.Bold))
            {
                int w = (_compact ? 12 : 16) + 26;
                if (_caption.Length > 0 && !_compact) w += TextRenderer.MeasureText(_caption + ":", f1).Width;
                w += TextRenderer.MeasureText(Current() ?? "", f2).Width;
                NaturalWidth = _compact ? Math.Max(64, Math.Min(180, w)) : Math.Max(84, Math.Min(240, w));
                int target = _maxWidth > 0 ? Math.Min(NaturalWidth, _maxWidth) : NaturalWidth;
                if (Width != target) Width = target;
            }
            if (_compact || _multiSelect)
            {
                string val = FullTooltipValue();
                string tip = _caption.Length > 0 ? _caption + ": " + val : val;
                if (SharedTip.GetToolTip(this) != tip) SharedTip.SetToolTip(this, tip);
            }
            if (_autoHide) Visible = IsActive() && !_suppressed;
            Invalidate();
        }

        // Chiều rộng đã được đo theo pixel thật (Refit) → không để Windows phóng to thêm lần nữa
        // theo DPI, nếu không chip sẽ quá rộng và bị cắt mất chip phía sau.
        protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
        {
            base.ScaleControl(factor, specified & ~BoundsSpecified.Width);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            // Nếu đang lọc và người dùng bấm vào góc phải (nút ✕) -> đặt lại về mặc định
            if (IsActive() && e.X >= Width - 26 && _cb.Items.Count > 0)
            {
                ClearSelection();
                return;
            }

            var menu = new ContextMenuStrip { ShowImageMargin = false, Font = new Font(ThemeManager.FontFamily, 9.5F), BackColor = Color.White };
            bool keepOpen = false;
            menu.Closing += (s, ev) =>
            {
                if (keepOpen && ev.CloseReason == ToolStripDropDownCloseReason.ItemClicked)
                {
                    ev.Cancel = true;
                    keepOpen = false;
                }
            };
            for (int i = 0; i < _cb.Items.Count; i++)
            {
                int idx = i;
                bool sel = _multiSelect
                    ? (idx == 0 ? _selectedIndices.Count == 0 : _selectedIndices.Contains(idx))
                    : (idx == _cb.SelectedIndex);
                string prefix = _multiSelect && idx > 0 ? (sel ? "☑  " : "☐  ") : (sel ? "✓  " : "     ");
                var it = new ToolStripMenuItem(prefix + _cb.GetItemText(_cb.Items[i])) { ForeColor = sel ? ThemeManager.Primary : ThemeManager.Ink2 };
                it.Click += (s, ev) =>
                {
                    if (_multiSelect && idx > 0)
                    {
                        keepOpen = true;
                        ToggleIndex(idx);
                        // Cập nhật lại dấu tick trực tiếp trên menu đang mở
                        bool nowSel = _selectedIndices.Contains(idx);
                        it.Text = (nowSel ? "☑  " : "☐  ") + _cb.GetItemText(_cb.Items[idx]);
                        it.ForeColor = nowSel ? ThemeManager.Primary : ThemeManager.Ink2;
                        if (menu.Items.Count > 0 && menu.Items[0] is ToolStripMenuItem allItem)
                        {
                            bool none = _selectedIndices.Count == 0;
                            allItem.Text = (none ? "✓  " : "     ") + _cb.GetItemText(_cb.Items[0]);
                            allItem.ForeColor = none ? ThemeManager.Primary : ThemeManager.Ink2;
                        }
                    }
                    else
                    {
                        ToggleIndex(idx);
                    }
                };
                menu.Items.Add(it);
            }
            menu.Closed += (s, ev) => BeginInvoke((Action)(() => menu.Dispose()));
            menu.Show(this, new Point(0, Height + 4));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(SkinUtil.Backdrop(this));
            bool active = IsActive();
            var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = SkinUtil.Round(r, r.Height / 2))
            {
                Color fill = active ? ThemeManager.PrimarySoft : (_hover ? ThemeManager.Surface2 : Color.White);
                using (var br = new SolidBrush(fill)) g.FillPath(br, path);
                using (var pen = new Pen(active ? Color.FromArgb(110, ThemeManager.Primary) : ThemeManager.Line)) g.DrawPath(pen, path);
            }
            Color c = active ? ThemeManager.Primary : ThemeManager.Ink2;
            int x = _compact ? 12 : 14;
            using (var f1 = new Font(ThemeManager.FontFamily, 8.5F))
            using (var f2 = new Font(ThemeManager.FontFamily, 8.5F, FontStyle.Bold))
            {
                if (_caption.Length > 0 && !_compact)
                {
                    string cap = _caption + ":";
                    TextRenderer.DrawText(g, cap, f1, new Rectangle(x, 0, Width, Height), ThemeManager.Muted,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
                    x += TextRenderer.MeasureText(g, cap, f1, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width + 4;
                }
                TextRenderer.DrawText(g, Current() ?? "", f2, new Rectangle(x, 0, Math.Max(10, Width - x - 24), Height), c,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
            }
            if (active)
            {
                using (var fClear = new Font(ThemeManager.FontFamily, 7.5F, FontStyle.Bold))
                    TextRenderer.DrawText(g, "✕", fClear, new Rectangle(Width - 24, 0, 16, Height), ThemeManager.Primary,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
            }
            else
            {
                using (var fi = ThemeManager.Icon(7F))
                    TextRenderer.DrawText(g, ThemeManager.Glyph.ChevronDown, fi, new Rectangle(Width - 24, 0, 14, Height), ThemeManager.Muted,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
            }
        }
    }
}
