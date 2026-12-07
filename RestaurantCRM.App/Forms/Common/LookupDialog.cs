using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RestaurantCRM.App.Controls;
using RestaurantCRM.App.Helpers;
using RestaurantCRM.Shared;

namespace RestaurantCRM.App.Forms.Common
{
    /// <summary>Định nghĩa một cột hiển thị trong <see cref="LookupDialog{T}"/>.</summary>
    public sealed class LookupColumn<T>
    {
        public string Header { get; set; }
        public float FillWeight { get; set; } = 100f;
        public int MinWidth { get; set; } = 70;
        public DataGridViewContentAlignment Align { get; set; } = DataGridViewContentAlignment.MiddleLeft;
        public bool Bold { get; set; }
        public Color? ForeColor { get; set; }
        public Func<T, string> Value { get; set; }

        public LookupColumn(
            string header,
            Func<T, string> value,
            float fillWeight = 100f,
            DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft,
            bool bold = false,
            Color? foreColor = null,
            int minWidth = 70)
        {
            Header = header;
            Value = value;
            FillWeight = fillWeight;
            Align = align;
            Bold = bold;
            ForeColor = foreColor;
            MinWidth = minWidth;
        }
    }

    /// <summary>
    /// Hộp thoại tra cứu dùng chung cho các nút 3 chấm ("...").
    /// Hỗ trợ tìm kiếm tiếng Việt không dấu tức thì, điều hướng phím ↑/↓ + Enter và nhấp đúp để chọn.
    /// </summary>
    public sealed class LookupDialog<T> : CrmDialog where T : class
    {
        private readonly IList<T> _allItems;
        private readonly IList<LookupColumn<T>> _columns;
        private readonly Func<T, string[]> _searchFields;
        private readonly Func<T, bool> _isInitialSelected;
        private readonly List<T> _filtered = new List<T>();

        private readonly TextBox _txtSearch;
        private readonly Label _lblCount;
        private readonly DataGridView _grid;

        public T SelectedItem { get; private set; }

        public LookupDialog(
            string title,
            string subtitle,
            string searchPlaceholder,
            IList<T> items,
            IList<LookupColumn<T>> columns,
            Func<T, string[]> searchFields,
            Func<T, bool> isInitialSelected = null,
            int width = 760,
            int bodyHeight = 420)
            : base(title, subtitle, width, bodyHeight, "Chọn", "Đóng")
        {
            _allItems = items ?? new List<T>();
            _columns = columns ?? throw new ArgumentNullException(nameof(columns));
            _searchFields = searchFields ?? (x => _columns.Select(c => c.Value(x)).ToArray());
            _isInitialSelected = isInitialSelected;

            int innerW = width - Gutter * 2;

            // 1. Thanh tìm kiếm phía trên
            var topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Color.White,
                Padding = new Padding(0, 0, 0, 10)
            };

            _txtSearch = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font(ThemeManager.FontFamily, 10F)
            };
            if (!string.IsNullOrWhiteSpace(searchPlaceholder))
                UiStyler.SetPlaceholder(_txtSearch, searchPlaceholder);

            _txtSearch.TextChanged += (s, e) => ApplyFilter(_txtSearch.Text);
            _txtSearch.KeyDown += OnSearchKeyDown;

            topBar.Controls.Add(_txtSearch);

            // 2. Bảng kết quả
            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 36,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            };
            _grid.RowTemplate.Height = 34;

            for (int i = 0; i < _columns.Count; i++)
            {
                var c = _columns[i];
                var col = new DataGridViewTextBoxColumn
                {
                    Name = "col_" + i,
                    HeaderText = c.Header,
                    FillWeight = c.FillWeight,
                    MinimumWidth = c.MinWidth,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                col.DefaultCellStyle.Alignment = c.Align;
                col.HeaderCell.Style.Alignment = c.Align;
                if (c.Bold)
                    col.DefaultCellStyle.Font = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold);
                if (c.ForeColor.HasValue)
                    col.DefaultCellStyle.ForeColor = c.ForeColor.Value;
                _grid.Columns.Add(col);
            }

            _grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) ConfirmSelection();
            };
            _grid.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    ConfirmSelection();
                }
            };
            _grid.SelectionChanged += (s, e) => UpdatePrimaryEnabled();

            // 3. Dòng đếm & hướng dẫn phía dưới bảng
            _lblCount = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 26,
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font(ThemeManager.FontFamily, 8.5F),
                ForeColor = ThemeManager.Muted,
                UseMnemonic = false
            };

            Body.Controls.Add(_grid);
            Body.Controls.Add(topBar);
            Body.Controls.Add(_lblCount);
            _grid.BringToFront();

            PrimaryButton.Click += (s, e) => ConfirmSelection();

            ApplyFilter(string.Empty, true);
            UiStyler.Apply(this);

            Shown += (s, e) =>
            {
                _txtSearch.Focus();
                _txtSearch.SelectAll();
            };
        }

        private void OnSearchKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                MoveSelection(1);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Up)
            {
                MoveSelection(-1);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                ConfirmSelection();
            }
        }

        private void MoveSelection(int delta)
        {
            if (_grid.Rows.Count == 0) return;
            int idx = _grid.CurrentRow != null ? _grid.CurrentRow.Index : -1;
            int next = Math.Max(0, Math.Min(_grid.Rows.Count - 1, idx + delta));
            SelectRow(next);
        }

        private void SelectRow(int index)
        {
            if (index < 0 || index >= _grid.Rows.Count) return;
            _grid.ClearSelection();
            _grid.Rows[index].Selected = true;
            _grid.CurrentCell = _grid.Rows[index].Cells[0];
            if (index < _grid.FirstDisplayedScrollingRowIndex ||
                index >= _grid.FirstDisplayedScrollingRowIndex + Math.Max(1, _grid.DisplayedRowCount(false)))
            {
                _grid.FirstDisplayedScrollingRowIndex = index;
            }
        }

        private void ApplyFilter(string query, bool selectInitial = false)
        {
            _filtered.Clear();
            foreach (var item in _allItems)
            {
                if (item == null) continue;
                if (string.IsNullOrWhiteSpace(query) || TimKiemTiengViet.Khop(query, _searchFields(item)))
                    _filtered.Add(item);
            }

            _grid.SuspendLayout();
            _grid.Rows.Clear();
            int initialIndex = -1;
            for (int r = 0; r < _filtered.Count; r++)
            {
                var item = _filtered[r];
                var values = new object[_columns.Count];
                for (int c = 0; c < _columns.Count; c++)
                    values[c] = _columns[c].Value(item) ?? "";
                int rowIdx = _grid.Rows.Add(values);
                _grid.Rows[rowIdx].Tag = item;
                if (selectInitial && initialIndex < 0 && _isInitialSelected != null && _isInitialSelected(item))
                    initialIndex = rowIdx;
            }
            _grid.ResumeLayout();

            if (_grid.Rows.Count > 0)
                SelectRow(initialIndex >= 0 ? initialIndex : 0);

            _lblCount.Text = _filtered.Count == _allItems.Count
                ? $"Hiển thị {_filtered.Count} mục  •  Phím ↑ / ↓ để chọn, Enter hoặc nhấp đúp để điền dữ liệu"
                : $"Tìm thấy {_filtered.Count} / {_allItems.Count} mục  •  Enter hoặc nhấp đúp để chọn";

            UpdatePrimaryEnabled();
        }

        private void UpdatePrimaryEnabled()
        {
            if (PrimaryButton != null)
                PrimaryButton.Enabled = GetCurrentItem() != null;
        }

        private T GetCurrentItem()
        {
            if (_grid.CurrentRow != null && _grid.CurrentRow.Index >= 0)
                return _grid.CurrentRow.Tag as T;
            if (_grid.SelectedRows.Count > 0)
                return _grid.SelectedRows[0].Tag as T;
            return null;
        }

        private void ConfirmSelection()
        {
            var item = GetCurrentItem();
            if (item == null) return;
            SelectedItem = item;
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    /// <summary>Tạo nút 3 chấm ("...") thống nhất giao diện cho các ô nhập cần tra cứu nhanh.</summary>
    public static class LookupButton
    {
        public static Button Create(string tooltipText, ToolTip tip = null)
        {
            var btn = new Button
            {
                Text = "...",
                Font = new Font(ThemeManager.FontFamily, 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseMnemonic = false,
                Padding = Padding.Empty,
                TextAlign = ContentAlignment.MiddleCenter,
                TabStop = true
            };
            ButtonSkin.SetKind(btn, ButtonSkin.Kind.Secondary);
            ButtonSkin.HideIcon(btn);
            if (!string.IsNullOrWhiteSpace(tooltipText))
            {
                var t = tip ?? new ToolTip();
                t.SetToolTip(btn, tooltipText);
            }
            return btn;
        }
    }
}
