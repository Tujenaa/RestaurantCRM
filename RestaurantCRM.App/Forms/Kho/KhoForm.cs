using RestaurantCRM.Shared;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.App.Helpers;
using RestaurantCRM.App.Controls;
using RestaurantCRM.App.Forms.NhaCungCap;
using RestaurantCRM.App.Models;
using RestaurantCRM.App.Services;

namespace RestaurantCRM.App.Forms.Kho
{
    public partial class KhoForm : Form
    {
        private readonly KhoService _khoService;
        private readonly NguyenLieuService _nguyenLieuService;
        private readonly BindingSource _bindingSource = new BindingSource();
        private List<TonKhoDto> _allTonKho = new List<TonKhoDto>();

        // "Tìm theo" (mặc định: tất cả)
        private readonly SearchScopes<TonKhoDto> _scopes = new SearchScopes<TonKhoDto>("Kho")
            .AddAll("Tìm theo mã, tên nguyên liệu, đơn vị tính...", x => new[] { x.TrangThaiHienThi })
            .Add("Tên nguyên liệu", "Tên", "Tìm theo tên nguyên liệu...", x => new[] { x.TenNguyenLieu })
            .Add("Mã nguyên liệu", "Mã", "Tìm theo mã nguyên liệu...", x => new[] { x.MaNguyenLieu })
            .Add("Đơn vị tính", "ĐVT", "Tìm theo đơn vị tính...", x => new[] { x.DonViTinh });
        private readonly Timer _refreshTimer;
        private readonly MultiFilterState _filters = new MultiFilterState();
        private bool _isRefreshing = false;
        private readonly ComboBox _cboDonVi = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _cboTrangThaiNhap = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Label _lblCount = new Label { Text = "" };
        private bool _updatingFilterUnits = false;

        // Nghiệp vụ sổ kho (tạo bằng code, không sửa Designer)
        private readonly Button _btnKiemKe = CrmDialog.MakeButton("Kiểm kê", ButtonSkin.Kind.Secondary, 96);

        public KhoForm()
        {
            InitializeComponent();
            _scopes.Changed += (s, e) => FilterData();

            // 1. Chống chớp giật màn hình (Flickering): Kích hoạt DoubleBuffering cho Form và DataGridView
            this.DoubleBuffered = true;
            UiStyler.EnableDoubleBuffered(dgvKho);

            // 2. Tắt AutoGenerateColumns và liên kết qua BindingSource
            dgvKho.AutoGenerateColumns = false;
            dgvKho.AllowUserToResizeColumns = true;
            dgvKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvKho.ScrollBars = ScrollBars.Both;
            dgvKho.DataSource = _bindingSource;

            var httpClient = ApiHttp.Create();
            _khoService = new KhoService(httpClient);
            _nguyenLieuService = new NguyenLieuService(httpClient);
            cboBoLoc.SelectedIndex = 0;

            _cboDonVi.Items.Add("Tất cả ĐVT");
            _cboDonVi.SelectedIndex = 0;
            _cboDonVi.SelectedIndexChanged += (s, e) => { if (!_updatingFilterUnits) FilterData(preserveSelection: false); };

            _cboTrangThaiNhap.Items.AddRange(new object[] { "Tất cả", "Đang nhập", "Ngừng nhập" });
            _cboTrangThaiNhap.SelectedIndex = 0;
            _cboTrangThaiNhap.SelectedIndexChanged += (s, e) => FilterData(preserveSelection: false);

            SetupContextMenu();

            _btnKiemKe.Click += async (s, e) => await MoKiemKeAsync(GetSelected()?.MaNguyenLieu);
            var tip = new ToolTip();
            tip.SetToolTip(_btnKiemKe, "Nhập số đếm thực tế, ghi điều chỉnh chênh lệch vào sổ kho (nhập sai, hao hụt, hư hỏng)");

            // 3. Tăng chu kỳ timer lên 15 giây và chỉ cập nhật khi dữ liệu có thay đổi thật sự
            _refreshTimer = new Timer { Interval = 15000 };
            _refreshTimer.Tick += async (s, e) => await LoadKhoSilently();
            this.Activated += async (s, e) => await LoadKhoSilently();
            this.FormClosing += (s, e) => {
                _refreshTimer.Stop();
                _refreshTimer.Dispose();
            };

            // Bố cục hiện đại thống nhất (giữ nguyên toàn bộ control & sự kiện của Designer)
            // Màu chip số liệu theo bảng màu chung
            lblTongMon.Tag = ThemeManager.Ink2; lblDuHang.Tag = ThemeManager.Green;
            lblSapHet.Tag = ThemeManager.Amber; lblHetHang.Tag = ThemeManager.Red;
            PageKit.BuildListPage(this, new ListPageSpec
            {
                Title = lblTieuDe,
                Subtitle = lblSub,
                HeaderActions = new Control[] { btnLamMoi, _btnKiemKe, btnLapPhieuNhap },
                PrimaryActions = new[] { btnThemNguyenLieu },
                KpiLabels = new[] { lblTongMon, lblDuHang, lblSapHet, lblHetHang },
                KpiCompact = true,
                Search = txtTimKiem,
                SearchPlaceholder = "Tìm theo mã, tên nguyên liệu, đơn vị tính...",
                SearchScopes = _scopes,
                Filters = new[]
                {
                    new FilterSpec(cboBoLoc, lblBoLoc),
                    new FilterSpec(_cboDonVi, new Label { Text = "Đơn vị" }),
                    new FilterSpec(_cboTrangThaiNhap, new Label { Text = "Trạng thái nhập" })
                },
                MultiSelectFilters = true,
                OnFilterChanged = (sel, isOr) => { _filters.Update(sel, isOr); FilterData(); },
                CountLabel = _lblCount,
                Grid = dgvKho
            });
        }

        private void SetupContextMenu()
        {
            var contextMenu = new ContextMenuStrip();
            var mnuQuanLyNL = new ToolStripMenuItem("Quản lý danh mục nguyên liệu", null, btnThemNguyenLieu_Click);
            var mnuSua = new ToolStripMenuItem("Sửa thông tin nguyên liệu", null, (s, e) => SuaNguyenLieu_Click(s, e));
            var mnuTheKho = new ToolStripMenuItem("Xem thẻ kho (lịch sử nhập / xuất)", null, (s, e) => MoTheKho());
            var mnuKiemKe = new ToolStripMenuItem("Kiểm kê nguyên liệu này", null, async (s, e) => await MoKiemKeAsync(GetSelected()?.MaNguyenLieu));

            contextMenu.Items.AddRange(new ToolStripItem[] { mnuTheKho, mnuKiemKe, new ToolStripSeparator(), mnuQuanLyNL, mnuSua });
            contextMenu.Opening += (s, e) =>
            {
                var sel = GetSelected();
                mnuTheKho.Enabled = mnuKiemKe.Enabled = mnuSua.Enabled = sel != null;
            };
            dgvKho.ContextMenuStrip = contextMenu;
        }

        private async void KhoForm_Load(object sender, EventArgs e)
        {
            await LoadKho();
            if (!IsDisposed && !Disposing) _refreshTimer.Start();
        }

        private async Task LoadKho()
        {
            try
            {
                _allTonKho = await _khoService.GetTonKhoAsync() ?? new List<TonKhoDto>();
                if (IsDisposed || Disposing) return;
                PopulateUnitFilter();
                UpdateThongKe();
                FilterData(preserveSelection: false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu tồn kho từ API: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateUnitFilter()
        {
            _updatingFilterUnits = true;
            try
            {
                string prev = _cboDonVi.SelectedItem as string;
                var units = _allTonKho
                    .Select(x => x.DonViTinh)
                    .Where(u => !string.IsNullOrWhiteSpace(u))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(u => u)
                    .ToList();

                _cboDonVi.Items.Clear();
                _cboDonVi.Items.Add("Tất cả ĐVT");
                foreach (var u in units) _cboDonVi.Items.Add(u);

                int idx = !string.IsNullOrEmpty(prev) ? _cboDonVi.Items.IndexOf(prev) : 0;
                _cboDonVi.SelectedIndex = idx >= 0 ? idx : 0;
            }
            finally
            {
                _updatingFilterUnits = false;
            }
        }

        private async Task LoadKhoSilently()
        {
            if (_isRefreshing || IsDisposed) return;
            _isRefreshing = true;
            try
            {
                var fresh = await _khoService.GetTonKhoAsync();
                if (fresh != null && !IsDisposed)
                {
                    // Smart Refresh: Chỉ cập nhật bảng khi dữ liệu thực sự có sự thay đổi
                    if (!HasTonKhoChanged(_allTonKho, fresh))
                    {
                        return; // Dữ liệu không thay đổi -> giữ nguyên giao diện, 0% chớp nháy
                    }

                    _allTonKho = fresh;
                    UpdateThongKe();
                    FilterData(preserveSelection: true);
                }
            }
            catch
            {
                // Bỏ qua lỗi ngầm khi polling
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private bool HasTonKhoChanged(List<TonKhoDto> oldList, List<TonKhoDto> newList)
        {
            if (oldList == null || newList == null) return true;
            if (oldList.Count != newList.Count) return true;
            for (int i = 0; i < oldList.Count; i++)
            {
                var a = oldList[i];
                var b = newList[i];
                if (a.MaNguyenLieu != b.MaNguyenLieu ||
                    a.SoLuongTon != b.SoLuongTon ||
                    a.GiaNhapGanNhat != b.GiaNhapGanNhat ||
                    a.CanhBao != b.CanhBao ||
                    a.TonToiThieu != b.TonToiThieu ||
                    a.GiaVonBinhQuan != b.GiaVonBinhQuan ||
                    a.TenNguyenLieu != b.TenNguyenLieu ||
                    a.DonViTinh != b.DonViTinh ||
                    a.TrangThai != b.TrangThai)
                {
                    return true;
                }
            }
            return false;
        }

        private void UpdateThongKe()
        {
            // Mức cảnh báo do API tính theo tồn tối thiểu của từng nguyên liệu (không dùng ngưỡng cố định)
            int tongSo = _allTonKho.Count;
            int hetHang = _allTonKho.Count(x => MucCanhBao(x) == "HetHang");
            int sapHet = _allTonKho.Count(x => MucCanhBao(x) == "SapHet");
            int duHang = _allTonKho.Count(x => MucCanhBao(x) == "DuHang");

            lblTongMon.Text = $"Tổng: {tongSo} loại NL";
            lblDuHang.Text = $"Đủ hàng: {duHang}";
            lblSapHet.Text = $"Sắp hết: {sapHet}";
            lblHetHang.Text = $"Đã hết: {hetHang}";
        }

        /// <summary>HetHang / SapHet / DuHang: lấy từ API; API cũ không trả thì tự tính theo tồn tối thiểu.</summary>
        private static string MucCanhBao(TonKhoDto x)
        {
            if (!string.IsNullOrEmpty(x.CanhBao)) return x.CanhBao;
            if (x.SoLuongTon <= 0) return "HetHang";
            return x.SoLuongTon <= x.TonToiThieu ? "SapHet" : "DuHang";
        }

        private void FilterData(bool preserveSelection = false)
        {
            var keyword = (txtTimKiem.Text ?? "").Trim();
            var locIndices = _filters.Indices(cboBoLoc);
            var units = _filters.Texts(_cboDonVi);
            var nhapIndices = _filters.Indices(_cboTrangThaiNhap);

            var filtered = _allTonKho.Where(item => {
                // Lọc từ khóa (không dấu + đa từ)
                if (!_scopes.Matches(keyword, item))
                    return false;

                bool matchUnit = units.Count == 0 || (!string.IsNullOrEmpty(item.DonViTinh) && units.Contains(item.DonViTinh));

                bool isNgungNhap = string.Equals(item.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase);
                bool matchNhap = nhapIndices.Length == 0 || nhapIndices.Any(idx => (idx == 1 && !isNgungNhap) || (idx == 2 && isNgungNhap));

                string muc = MucCanhBao(item);
                bool matchLoc = locIndices.Length == 0 || locIndices.Any(idx =>
                    (idx == 1 && muc == "SapHet") ||
                    (idx == 2 && muc == "HetHang") ||
                    (idx == 3 && muc == "DuHang"));

                return _filters.MatchesGroups(
                    (locIndices.Length > 0, matchLoc),
                    (units.Count > 0, matchUnit),
                    (nhapIndices.Length > 0, matchNhap));
            }).ToList();

            _lblCount.Text = filtered.Count == _allTonKho.Count
                ? $"Hiển thị {filtered.Count} loại NL"
                : $"Hiển thị {filtered.Count} / {_allTonKho.Count} loại NL";

            int scrollIndex = -1;
            string selectedMa = null;
            if (preserveSelection)
            {
                try { scrollIndex = dgvKho.FirstDisplayedScrollingRowIndex; } catch { }
                selectedMa = GetSelected()?.MaNguyenLieu;
            }

            // Gán trực tiếp qua BindingSource KHÔNG dùng dgvKho.DataSource = null để tránh chớp trắng bảng
            _bindingSource.DataSource = filtered;
            _bindingSource.ResetBindings(false);

            if (preserveSelection)
            {
                if (scrollIndex >= 0 && scrollIndex < dgvKho.Rows.Count)
                {
                    try { dgvKho.FirstDisplayedScrollingRowIndex = scrollIndex; } catch { }
                }
                if (!string.IsNullOrEmpty(selectedMa))
                {
                    for (int i = 0; i < dgvKho.Rows.Count; i++)
                    {
                        if (dgvKho.Rows[i].DataBoundItem is TonKhoDto item && item.MaNguyenLieu == selectedMa)
                        {
                            dgvKho.Rows[i].Selected = true;
                            try { dgvKho.CurrentCell = dgvKho.Rows[i].Cells[0]; } catch { }
                            break;
                        }
                    }
                }
            }
        }

        private void dgvKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvKho.Rows.Count) return;

            var row = dgvKho.Rows[e.RowIndex];
            if (row.DataBoundItem is TonKhoDto item)
            {
                bool isNgungNhap = string.Equals(item.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase);

                if (isNgungNhap)
                {
                    // Những món ngừng nhập chuyển màu xám toàn bộ dòng
                    row.DefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                    row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 232, 240);
                    row.DefaultCellStyle.SelectionForeColor = Color.FromArgb(100, 116, 139);
                }
                else if (MucCanhBao(item) == "HetHang")
                {
                    // Đã hết hàng: nền trắng, trạng thái hiển thị bằng pill đỏ ở cột Trạng thái
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = ThemeManager.Ink2;
                    row.DefaultCellStyle.SelectionBackColor = ThemeManager.PrimarySoft;
                    row.DefaultCellStyle.SelectionForeColor = ThemeManager.Ink;
                }
                else if (MucCanhBao(item) == "SapHet")
                {
                    // Sắp hết hàng: nền trắng, trạng thái hiển thị bằng pill vàng
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = ThemeManager.Ink2;
                    row.DefaultCellStyle.SelectionBackColor = ThemeManager.PrimarySoft;
                    row.DefaultCellStyle.SelectionForeColor = ThemeManager.Ink;
                }
                else
                {
                    // Đủ hàng: xen kẽ trắng và xám nhẹ
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = ThemeManager.Ink2;
                    row.DefaultCellStyle.SelectionBackColor = ThemeManager.PrimarySoft;
                    row.DefaultCellStyle.SelectionForeColor = ThemeManager.Ink;
                }

                // Định dạng trực quan cột Trạng Thái Kho
                if (e.ColumnIndex >= 0 && dgvKho.Columns[e.ColumnIndex].DataPropertyName == "TrangThaiHienThi")
                {
                    var muc = MucCanhBao(item);
                    if (muc == "HetHang")
                    {
                        e.Value = "Đã hết hàng";
                    }
                    else if (muc == "SapHet")
                    {
                        e.Value = item.TonToiThieu > 0
                            ? "Sắp hết (≤ " + DonViTinhHelper.HienThi(item.TonToiThieu) + ")"
                            : "Sắp hết hàng";
                    }
                    else
                    {
                        e.Value = "Còn đủ hàng";
                    }
                    e.FormattingApplied = true;
                }

                // Số lượng tồn: đơn vị đo lường 2 chữ số thập phân, đơn vị đếm số nguyên
                if (e.ColumnIndex >= 0 && dgvKho.Columns[e.ColumnIndex].DataPropertyName == "SoLuongTon")
                {
                    e.Value = DonViTinhHelper.HienThi(item.SoLuongTon);
                    e.FormattingApplied = true;
                }
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            Debounce.Run(txtTimKiem, () => FilterData(preserveSelection: false));
        }

        private void cboBoLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterData(preserveSelection: false);
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            cboBoLoc.SelectedIndex = 0;
            await LoadKho();
        }

        private async void btnLapPhieuNhap_Click(object sender, EventArgs e)
        {
            var selected = GetSelected();
            string defaultMaNL = (selected != null && selected.TrangThai == "Active") ? selected.MaNguyenLieu : null;

            using (var dialog = new PhieuNhapDialog(defaultMaNL))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    // Sau khi nhập kho thành công, tự động tải lại bảng tồn kho
                    await LoadKho();
                }
            }
        }

        private void dgvKho_DoubleClick(object sender, EventArgs e)
        {
            SuaNguyenLieu_Click(sender, e);
        }

        private async void btnThemNguyenLieu_Click(object sender, EventArgs e)
        {
            using (var form = new NguyenLieuForm())
            {
                form.ShowDialog(this);
                await LoadKho();
            }
        }

        private async void SuaNguyenLieu_Click(object sender, EventArgs e)
        {
            var selected = GetSelected();
            if (selected == null)
            {
                MessageBox.Show("Vui lòng chọn một mặt hàng trong danh sách để sửa thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nlDto = new NguyenLieuDto
            {
                MaNguyenLieu = selected.MaNguyenLieu,
                TenNguyenLieu = selected.TenNguyenLieu,
                DonViTinh = selected.DonViTinh,
                GiaNhapGanNhat = selected.GiaNhapGanNhat,
                SoLuongTon = selected.SoLuongTon,
                TonToiThieu = selected.TonToiThieu,
                TrangThai = selected.TrangThai
            };

            using (var dialog = new NguyenLieuDialog(_nguyenLieuService, nlDto))
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadKho();
                }
            }
        }

        // ── Sổ kho: kiểm kê, thẻ kho ─────────────────────────────────────────

        private async Task MoKiemKeAsync(string maNguyenLieuChon)
        {
            // Lấy tồn mới nhất trước khi đếm (bảng có thể đang hiển thị số của 15 giây trước)
            var fresh = await _khoService.GetTonKhoAsync();
            if (fresh != null && fresh.Count > 0) _allTonKho = fresh;
            using (var dlg = new KiemKeDialog(_khoService, _allTonKho, maNguyenLieuChon))
            {
                if (Notify.ShowDialog(dlg, this) == DialogResult.OK) await LoadKho();
            }
        }

        private void MoTheKho()
        {
            var sel = GetSelected();
            if (sel == null)
            {
                Notify.Warn(this, "Vui lòng chọn một nguyên liệu để xem thẻ kho.");
                return;
            }
            using (var dlg = new TheKhoDialog(_khoService, sel.MaNguyenLieu, sel.TenNguyenLieu))
            {
                Notify.ShowDialog(dlg, this);
            }
        }

        private TonKhoDto GetSelected()
        {
            if (dgvKho.SelectedRows.Count > 0)
            {
                return dgvKho.SelectedRows[0].DataBoundItem as TonKhoDto;
            }
            return null;
        }
    }
}