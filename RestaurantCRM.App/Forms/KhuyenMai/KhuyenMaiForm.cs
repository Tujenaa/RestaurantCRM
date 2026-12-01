using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Controls;
using RestaurantCRM.AdminApp.Helpers;
using RestaurantCRM.AdminApp.Models;
using RestaurantCRM.AdminApp.Services;

namespace RestaurantCRM.AdminApp.Forms.KhuyenMai
{
    public class KhuyenMaiForm : Form
    {
        private readonly KhuyenMaiService _service;

        private List<ChuongTrinhDto> _chuongTrinhList = new List<ChuongTrinhDto>();

        // UI Stats
        private Label _lblStatTongCT;
        private Label _lblStatDangApDung;
        private Label _lblStatChuaDienRa;
        private Label _lblStatTongVoucher;

        // Danh sách chương trình khuyến mãi
        private DataGridView _dgvChuongTrinh;
        private TextBox _txtSearchCT;
        private ComboBox _cboStatusCT;
        private Label _lblCount;

        public KhuyenMaiForm()
        {
            _service = new KhuyenMaiService();

            Text = "Quản lý Khuyến Mãi & Voucher";
            Size = new Size(1220, 750);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ThemeManager.Bg;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            InitFormLayout();
            LoadAllDataAsync();
        }

        private void InitFormLayout()
        {
            Padding = new Padding(14, 6, 14, 10);

            // ── 1. Header (Tiêu đề + Thao tác nhanh) ─────────────────────
            var header = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = ThemeManager.Bg };
            var lblTitle = new Label
            {
                Text = "Quản lý khuyến mãi",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = ThemeManager.Ink,
                Location = new Point(10, 8),
                AutoSize = true,
                UseMnemonic = false
            };
            var lblSub = new Label
            {
                Text = "Quản trị chương trình khuyến mãi. Nhấp đúp vào chương trình để quản lý 3 nhóm voucher thuộc chương trình đó.",
                Font = new Font("Segoe UI", 9F),
                ForeColor = ThemeManager.Muted,
                Location = new Point(12, 44),
                AutoSize = false,
                Height = 20,
                AutoEllipsis = true,
                UseMnemonic = false
            };

            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = ThemeManager.Bg,
                Padding = new Padding(0, 14, 8, 0)
            };

            var btnTaoCT = new Button { Text = "+ Thêm chương trình" };
            ButtonSkin.SetKind(btnTaoCT, ButtonSkin.Kind.Primary);
            PageKit.FitButton(btnTaoCT);
            btnTaoCT.Margin = new Padding(8, 0, 0, 0);
            btnTaoCT.Click += (s, e) => OpenTaoChuongTrinhDialog();

            var btnRefresh = new Button { Text = "Làm mới dữ liệu" };
            ButtonSkin.SetKind(btnRefresh, ButtonSkin.Kind.Secondary);
            PageKit.FitButton(btnRefresh);
            btnRefresh.Margin = new Padding(8, 0, 0, 0);
            btnRefresh.Click += (s, e) => LoadAllDataAsync();

            actions.Controls.Add(btnTaoCT);
            actions.Controls.Add(btnRefresh);
            header.Controls.Add(actions);
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblSub);

            Action placeTitle = () =>
            {
                bool embedded = !TopLevel;
                lblTitle.Visible = !embedded;
                lblSub.Location = new Point(12, embedded ? 16 : 44);
                header.Height = embedded ? 54 : 76;
                actions.Padding = new Padding(0, embedded ? 4 : 14, 8, 0);
                lblSub.Width = Math.Max(120, actions.Left - lblSub.Left - 16);
            };
            placeTitle();
            ParentChanged += (s, e) => placeTitle();
            header.Resize += (s, e) => lblSub.Width = Math.Max(120, actions.Left - lblSub.Left - 16);
            actions.SizeChanged += (s, e) => lblSub.Width = Math.Max(120, actions.Left - lblSub.Left - 16);

            // ── 2. Thẻ KPI Thống kê ──────────────────────────────────────
            var kpis = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 96,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = ThemeManager.Bg
            };
            kpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            for (int i = 0; i < 4; i++) kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            _lblStatTongCT = new Label { Text = "0" };
            _lblStatDangApDung = new Label { Text = "0" };
            _lblStatChuaDienRa = new Label { Text = "0" };
            _lblStatTongVoucher = new Label { Text = "0" };

            kpis.Controls.Add(new KpiTile(_lblStatTongCT, "Tổng chương trình", ThemeManager.Primary) { Dock = DockStyle.Fill }, 0, 0);
            kpis.Controls.Add(new KpiTile(_lblStatDangApDung, "Đang áp dụng", ThemeManager.Green) { Dock = DockStyle.Fill }, 1, 0);
            kpis.Controls.Add(new KpiTile(_lblStatChuaDienRa, "Chưa diễn ra", ThemeManager.Amber) { Dock = DockStyle.Fill }, 2, 0);
            kpis.Controls.Add(new KpiTile(_lblStatTongVoucher, "Tổng số Voucher", ThemeManager.Violet) { Dock = DockStyle.Fill }, 3, 0);

            // ── 3. Khung Card chứa Danh sách chương trình khuyến mãi ─────
            var card = PageKit.NewCard();
            card.Dock = DockStyle.Fill;
            card.Padding = new Padding(16, 10, 16, 12);

            var btnOpenVoucher = KhuyenMaiUi.CreateToolButton("Xem Voucher", ButtonSkin.Kind.Soft);
            btnOpenVoucher.Click += (s, e) => OpenSelectedChuongTrinhVouchers();

            var btnEdit = KhuyenMaiUi.CreateToolButton("Chỉnh sửa", ButtonSkin.Kind.Secondary);
            btnEdit.Click += (s, e) => EditSelectedChuongTrinh();

            var btnDelete = KhuyenMaiUi.CreateToolButton("Xóa / Dừng", ButtonSkin.Kind.Danger);
            btnDelete.Click += async (s, e) => await DeleteSelectedChuongTrinhAsync();

            _txtSearchCT = new TextBox();
            _cboStatusCT = new ComboBox();
            _txtSearchCT.TextChanged += (s, e) => RenderChuongTrinhGrid();
            _cboStatusCT.SelectedIndexChanged += (s, e) => RenderChuongTrinhGrid();

            var toolbar = KhuyenMaiUi.CreateToolbar(btnOpenVoucher, btnEdit, btnDelete, _txtSearchCT, _cboStatusCT, "Tìm mã hoặc tên chương trình...");

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 34, BackColor = Color.White };
            footer.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Line))
                    e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };
            _lblCount = new Label
            {
                Text = "Hiển thị 0 chương trình",
                Dock = DockStyle.Left,
                AutoSize = false,
                Width = 240,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = ThemeManager.Muted,
                Padding = new Padding(2, 4, 0, 0)
            };
            var lblHint = new Label
            {
                Text = "Nhấp đúp vào chương trình để mở form quản lý 3 tab voucher",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = ThemeManager.Muted,
                Padding = new Padding(8, 4, 2, 0)
            };
            footer.Controls.Add(lblHint);
            footer.Controls.Add(_lblCount);

            _dgvChuongTrinh = KhuyenMaiUi.CreateStyledGrid();
            _dgvChuongTrinh.Columns.Add("MaChuongTrinh", "Mã CT");
            _dgvChuongTrinh.Columns.Add("TenChuongTrinh", "Tên chương trình khuyến mãi");
            _dgvChuongTrinh.Columns.Add("NgayBatDau", "Bắt đầu");
            _dgvChuongTrinh.Columns.Add("NgayKetThuc", "Kết thúc");
            _dgvChuongTrinh.Columns.Add("TrangThai", "Trạng thái");
            _dgvChuongTrinh.Columns.Add("SoLuongVoucher", "Tổng số Voucher");

            _dgvChuongTrinh.Columns["MaChuongTrinh"].Width = 125;
            _dgvChuongTrinh.Columns["TenChuongTrinh"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _dgvChuongTrinh.Columns["TenChuongTrinh"].FillWeight = 320;
            _dgvChuongTrinh.Columns["TenChuongTrinh"].MinimumWidth = 220;
            _dgvChuongTrinh.Columns["NgayBatDau"].Width = 120;
            _dgvChuongTrinh.Columns["NgayKetThuc"].Width = 120;
            _dgvChuongTrinh.Columns["TrangThai"].Width = 135;
            _dgvChuongTrinh.Columns["SoLuongVoucher"].Width = 145;

            _dgvChuongTrinh.CellFormatting += KhuyenMaiUi.FormatGridCell;
            _dgvChuongTrinh.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) OpenSelectedChuongTrinhVouchers();
            };
            _dgvChuongTrinh.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    OpenSelectedChuongTrinhVouchers();
                }
                else if (e.KeyCode == Keys.Delete)
                {
                    e.Handled = true;
                    await DeleteSelectedChuongTrinhAsync();
                }
            };
            PageKit.FitColumns(_dgvChuongTrinh);

            card.Controls.Add(_dgvChuongTrinh);
            card.Controls.Add(footer);
            card.Controls.Add(toolbar);
            _dgvChuongTrinh.BringToFront();

            Controls.Add(card);
            Controls.Add(kpis);
            Controls.Add(header);
            card.BringToFront();
        }

        // ================= DATA LOADING & RENDER =================
        private async void LoadAllDataAsync(string selectMaCT = null)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                if (selectMaCT == null) selectMaCT = GetSelectedChuongTrinh()?.MaChuongTrinh;

                _chuongTrinhList = await _service.GetChuongTrinhListAsync();
                if (IsDisposed || Disposing) return;

                RenderChuongTrinhGrid(selectMaCT);

                _lblStatTongCT.Text = _chuongTrinhList.Count.ToString("N0");
                _lblStatDangApDung.Text = _chuongTrinhList.Count(x => x.TrangThai == "Đang áp dụng").ToString("N0");
                _lblStatChuaDienRa.Text = _chuongTrinhList.Count(x => x.TrangThai == "Chưa diễn ra").ToString("N0");
                _lblStatTongVoucher.Text = _chuongTrinhList.Sum(x => x.SoLuongVoucher).ToString("N0");
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    MessageBox.Show(this, "Lỗi khi tải dữ liệu khuyến mãi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && !Disposing) Cursor = Cursors.Default;
            }
        }

        private void RenderChuongTrinhGrid(string selectMaCT = null)
        {
            if (_dgvChuongTrinh == null) return;
            string keyword = _txtSearchCT?.Text?.Trim() ?? "";
            string statusFilter = _cboStatusCT?.SelectedItem?.ToString() ?? "Tất cả trạng thái";

            var filtered = _chuongTrinhList.Where(ct =>
            {
                if (!UiStyler.MatchesSearch(keyword, ct.MaChuongTrinh, ct.TenChuongTrinh))
                    return false;
                if (statusFilter != "Tất cả trạng thái" && ct.TrangThai != statusFilter) return false;
                return true;
            }).ToList();

            _dgvChuongTrinh.Rows.Clear();
            int restoreIdx = -1;
            foreach (var ct in filtered)
            {
                int idx = _dgvChuongTrinh.Rows.Add(
                    ct.MaChuongTrinh,
                    ct.TenChuongTrinh,
                    string.IsNullOrEmpty(ct.NgayBatDau) ? "-" : ct.NgayBatDau,
                    string.IsNullOrEmpty(ct.NgayKetThuc) ? "Vô thời hạn" : ct.NgayKetThuc,
                    ct.TrangThai,
                    ct.SoLuongVoucher
                );
                _dgvChuongTrinh.Rows[idx].Tag = ct;
                if (!string.IsNullOrEmpty(selectMaCT) && string.Equals(ct.MaChuongTrinh, selectMaCT, StringComparison.OrdinalIgnoreCase))
                {
                    restoreIdx = idx;
                }
            }

            if (restoreIdx >= 0 && restoreIdx < _dgvChuongTrinh.Rows.Count)
            {
                _dgvChuongTrinh.ClearSelection();
                _dgvChuongTrinh.Rows[restoreIdx].Selected = true;
                _dgvChuongTrinh.CurrentCell = _dgvChuongTrinh.Rows[restoreIdx].Cells[0];
            }

            if (_lblCount != null)
            {
                _lblCount.Text = filtered.Count == _chuongTrinhList.Count
                    ? $"Hiển thị {filtered.Count} chương trình"
                    : $"Hiển thị {filtered.Count} / {_chuongTrinhList.Count} chương trình";
            }
        }

        private ChuongTrinhDto GetSelectedChuongTrinh()
        {
            if (_dgvChuongTrinh == null || _dgvChuongTrinh.SelectedRows.Count == 0) return null;
            var row = _dgvChuongTrinh.SelectedRows[0];
            var dto = row.Tag as ChuongTrinhDto;
            if (dto != null) return dto;

            string maCT = row.Cells["MaChuongTrinh"].Value?.ToString();
            return _chuongTrinhList.FirstOrDefault(x => x.MaChuongTrinh == maCT);
        }

        // ================= ACTIONS =================
        private void OpenSelectedChuongTrinhVouchers()
        {
            var item = GetSelectedChuongTrinh();
            if (item == null)
            {
                MessageBox.Show(this, "Vui lòng chọn một chương trình khuyến mãi để xem danh sách voucher.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new ChuongTrinhVoucherForm(_service, item))
            {
                frm.ShowDialog(this);
                if (frm.HasChanges)
                {
                    LoadAllDataAsync(item.MaChuongTrinh);
                }
            }
        }

        private void OpenTaoChuongTrinhDialog()
        {
            using (var dlg = new ChuongTrinhDialog(_service))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadAllDataAsync();
                }
            }
        }

        private void EditSelectedChuongTrinh()
        {
            var item = GetSelectedChuongTrinh();
            if (item == null)
            {
                MessageBox.Show(this, "Vui lòng chọn chương trình cần chỉnh sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dlg = new ChuongTrinhDialog(_service, item))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadAllDataAsync(item.MaChuongTrinh);
                }
            }
        }

        private async Task DeleteSelectedChuongTrinhAsync()
        {
            var item = GetSelectedChuongTrinh();
            if (item == null)
            {
                MessageBox.Show(this, "Vui lòng chọn chương trình cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(this,
                $"Bạn có chắc chắn muốn xóa/dừng chương trình '{item.TenChuongTrinh}' không?\n\n(Hệ thống sẽ bảo vệ dữ liệu kế toán: nếu đã có đơn hàng sử dụng, chương trình sẽ được đóng kết thúc hiệu lực an toàn)",
                "Xác nhận xóa / dừng chương trình", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var (ok, msg) = await _service.DeleteChuongTrinhAsync(item.MaChuongTrinh);
            if (ok)
            {
                MessageBox.Show(this, msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllDataAsync();
            }
            else
            {
                MessageBox.Show(this, msg, "Không thể xử lý", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal static class KhuyenMaiUi
    {
        public static Panel CreateToolbar(
            Button btnPrimaryAction, Button btnEdit, Button btnDelete,
            TextBox txtSearch, ComboBox cboStatus,
            string searchPlaceholder)
        {
            var toolbar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
            toolbar.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Line))
                    e.Graphics.DrawLine(pen, 0, toolbar.Height - 1, toolbar.Width, toolbar.Height - 1);
            };

            var leftFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.White,
                Padding = new Padding(0, 10, 8, 0)
            };
            if (btnPrimaryAction != null) leftFlow.Controls.Add(btnPrimaryAction);
            if (btnEdit != null) leftFlow.Controls.Add(btnEdit);
            if (btnDelete != null) leftFlow.Controls.Add(btnDelete);

            var rightFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.White,
                Padding = new Padding(8, 8, 0, 0)
            };

            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Items.Clear();
            cboStatus.Items.AddRange(new object[] { "Tất cả trạng thái", "Đang áp dụng", "Chưa diễn ra", "Đã kết thúc" });
            cboStatus.SelectedIndex = 0;
            cboStatus.Visible = false;
            toolbar.Controls.Add(cboStatus);

            var chipStatus = new ComboChip(cboStatus, "Trạng thái")
            {
                Margin = new Padding(8, 0, 0, 0)
            };
            rightFlow.Controls.Add(chipStatus);

            var pillSearch = new PillSearch(txtSearch, searchPlaceholder)
            {
                Width = 270,
                Margin = new Padding(0, 0, 0, 0)
            };
            rightFlow.Controls.Add(pillSearch);

            Action syncSearchWidth = () =>
            {
                if (toolbar.IsDisposed || rightFlow.ClientSize.Width <= 40) return;
                int avail = rightFlow.ClientSize.Width - chipStatus.Width - chipStatus.Margin.Horizontal - rightFlow.Padding.Horizontal - 12;
                int target = Math.Max(180, Math.Min(300, avail));
                if (Math.Abs(pillSearch.Width - target) > 2) pillSearch.Width = target;
            };
            rightFlow.Resize += (s, e) => syncSearchWidth();
            chipStatus.SizeChanged += (s, e) => syncSearchWidth();

            toolbar.Controls.Add(rightFlow);
            toolbar.Controls.Add(leftFlow);
            rightFlow.BringToFront();
            return toolbar;
        }

        public static Button CreateToolButton(string text, ButtonSkin.Kind kind)
        {
            var btn = new Button { Text = text, Margin = new Padding(0, 0, 8, 0) };
            ButtonSkin.SetKind(btn, kind);
            PageKit.FitButton(btn);
            return btn;
        }

        public static DataGridView CreateStyledGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = ThemeManager.Paper,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
                RowTemplate = { Height = 46 },
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 44,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(238, 242, 246)
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = ThemeManager.Muted;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = ThemeManager.PrimarySoft;
            grid.DefaultCellStyle.SelectionForeColor = ThemeManager.Ink;
            UiStyler.StyleGrid(grid);
            return grid;
        }

        public static void FormatGridCell(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var grid = sender as DataGridView;
            if (grid == null || e.RowIndex < 0 || e.RowIndex >= grid.Rows.Count) return;

            var row = grid.Rows[e.RowIndex];
            string status = null;
            if (grid.Columns.Contains("TrangThai") && row.Cells["TrangThai"].Value != null)
            {
                status = row.Cells["TrangThai"].Value.ToString();
            }

            bool isEnded = status == "Đã kết thúc";

            if (isEnded)
            {
                e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                e.CellStyle.BackColor = Color.FromArgb(248, 250, 252);
                e.CellStyle.SelectionForeColor = Color.FromArgb(203, 213, 225);
            }

            string colName = grid.Columns[e.ColumnIndex].Name;
            if (colName == "TrangThai" && e.Value != null)
            {
                if (status == "Đang áp dụng")
                {
                    e.CellStyle.ForeColor = ThemeManager.Green;
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else if (isEnded)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(100, 116, 139);
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
                }
                else if (status == "Chưa diễn ra")
                {
                    e.CellStyle.ForeColor = ThemeManager.Amber;
                }
            }
            else if ((colName == "GiaTriDonToiThieu" || colName == "GiamToiDa") && e.Value != null)
            {
                if (double.TryParse(e.Value.ToString(), out var num))
                {
                    e.Value = num > 0 ? num.ToString("N0") + " đ" : "Không giới hạn";
                }
            }
        }
    }
}
