using RestaurantCRM.Shared;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.App.Config;
using RestaurantCRM.App.Controls;
using RestaurantCRM.App.Helpers;
using RestaurantCRM.App.Models;
using RestaurantCRM.App.Forms.Common;
using RestaurantCRM.App.Services;

namespace RestaurantCRM.App.Forms.MonAn
{
    public partial class MonAnForm : Form
    {
        private readonly MonAnService _monAnService;
        private readonly LoaiMonService _loaiMonService;
        private List<MonAnDto> _allMonAn = new List<MonAnDto>();
        private List<LoaiMonDto> _allLoaiMon = new List<LoaiMonDto>();
        private readonly Timer _refreshTimer;
        private bool _isRefreshing = false;
        private readonly Button _btnXoaMon;
        private readonly ComboBox _cboMucGia = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly SearchScopes<MonAnDto> _scopes;
        private IReadOnlyDictionary<ComboBox, int[]> _multiFilters;
        private bool _filterOrMode;

        private string TenLoai(MonAnDto m)
        {
            return _allLoaiMon.FirstOrDefault(x => x.MaLoaiMon == m.MaLoaiMon)?.TenLoaiMon ?? m.TenLoaiMon;
        }

        private static string NguyenLieuText(MonAnDto m)
        {
            return m.DinhLuong != null && m.DinhLuong.Count > 0 ? string.Join(" ", m.DinhLuong.Select(dl => dl.TenNguyenLieu)) : null;
        }

        public MonAnForm()
        {
            InitializeComponent();
            var httpClient = ApiHttp.Create();
            _monAnService = new MonAnService(httpClient);
            _loaiMonService = new LoaiMonService(httpClient);

            _btnXoaMon = new Button
            {
                Text = "Xóa Món",
                AutoSize = true,
                Cursor = Cursors.Hand,
                Height = 36,
                BackColor = Color.FromArgb(254, 242, 242),
                ForeColor = Color.FromArgb(220, 38, 38),
                FlatStyle = FlatStyle.Flat
            };
            _btnXoaMon.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            _btnXoaMon.Click += btnXoaMon_Click;

            SetupKpiCards();
            SetupSearchAndFilter();
            SetupGridDesign();

            // "Tìm theo": mặc định tất cả (thống nhất với các màn khác); có thể chọn riêng tên / mã / loại / mô tả / nguyên liệu
            _scopes = new SearchScopes<MonAnDto>("MonAn")
                .AddAll("Tìm tên, mã, loại, mô tả, nguyên liệu...")
                .Add("Tên món", "Tên", "Tìm theo tên món...", m => new[] { m.TenMonAn })
                .Add("Mã món", "Mã", "Tìm theo mã món...", m => new[] { m.MaMonAn })
                .Add("Loại món", "Loại", "Tìm theo loại món...", m => new[] { TenLoai(m) })
                .Add("Mô tả", "Mô tả", "Tìm trong mô tả món...", m => new[] { m.MoTa })
                .Add("Nguyên liệu", "Nguyên liệu", "Tìm theo nguyên liệu...", m => new[] { NguyenLieuText(m) });
            _scopes.Changed += (s, e) => FilterData();

            // Bố cục hiện đại thống nhất (giữ nguyên toàn bộ control & sự kiện của Designer)
            PageKit.BuildListPage(this, new ListPageSpec
            {
                Title = lblTieuDe,
                Subtitle = lblPhuDe,
                HeaderActions = new Control[] { btnLamMoi, btnLoaiMon, NhapExcelDialog.TaoNut(this, XuatNhapService.LoaiMonAn, "món ăn", "MENU_VIEW", () => LoadMonAn()) }.Where(c => c != null).ToArray(),
                PrimaryActions = new[] { btnThem },
                KpiHost = _kpiStrip,
                KpiCompact = true,
                Search = txtTimKiem,
                SearchPlaceholder = "Tìm theo tên món...",
                SearchScopes = _scopes,
                Filters = new[]
                {
                    new FilterSpec(cboLoaiMon, lblLoaiMon),
                    new FilterSpec(cboTrangThai, lblTrangThai),
                    new FilterSpec(_cboMucGia, new Label { Text = "Mức giá" })
                },
                MultiSelectFilters = true,
                OnFilterChanged = (sel, isOr) =>
                {
                    _multiFilters = sel;
                    _filterOrMode = isOr;
                    FilterData();
                },
                CountLabel = lblDemSoLuong,
                Grid = dgvMonAn,
                SecondaryActions = new[] { btnSua },
                DangerActions = new[] { btnNgungKinhDoanh, _btnXoaMon },
                FooterInfo = lblSelectionInfo
            });

            // Kích hoạt DoubleBuffering chống giật khung hình
            this.DoubleBuffered = true;
            try
            {
                typeof(DataGridView).InvokeMember("DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                    null, dgvMonAn, new object[] { true });
            }
            catch { }

            _refreshTimer = new Timer { Interval = 15000 };
            _refreshTimer.Tick += async (s, e) => await LoadMonAnSilently();
            this.Activated += async (s, e) => await LoadMonAnSilently();
            this.FormClosing += (s, e) => {
                _refreshTimer.Stop();
                _refreshTimer.Dispose();
            };
        }

        // Hàng số liệu gọn 1 dòng chip (thay cho 4 thẻ cao trong pnlKpis)
        private FlowLayoutPanel _kpiStrip;

        private void SetupKpiCards()
        {
            pnlKpis.Controls.Clear();
            _kpiStrip = KpiStrip.Create(
                CreateKpiChip("Tổng thực đơn", "0 món", ThemeManager.Ink2, out lblKpiTongMon),
                CreateKpiChip("Đang kinh doanh", "0 món", ThemeManager.Green, out lblKpiKinhDoanh),
                CreateKpiChip("Hết nguyên liệu", "0 món", ThemeManager.Amber, out lblKpiHetHang),
                CreateKpiChip("Ngừng kinh doanh", "0 món", ThemeManager.Red, out lblKpiNgungKD));
        }

        private Control CreateKpiChip(string title, string initialValue, Color accent, out Label lblValueRef)
        {
            // Nhãn giá trị ẩn: code cũ vẫn gán .Text như trước, chip tự cập nhật theo
            var lblValue = new Label { Text = initialValue };
            lblValueRef = lblValue;
            return new KpiChip(lblValue, title, accent);
        }

        private void SetupSearchAndFilter()
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.AddRange(new object[] {
                "Tất cả trạng thái",
                "Đang kinh doanh",
                "Sắp hết hàng (≤ 5 suất)",
                "Hết hàng",
                "Ngừng kinh doanh"
            });
            cboTrangThai.SelectedIndex = 0;

            _cboMucGia.Items.Clear();
            _cboMucGia.Items.AddRange(LocDuLieu.KhungGia);
            _cboMucGia.SelectedIndex = 0;
            _cboMucGia.SelectedIndexChanged += (s, e) => FilterData();
        }

        private void SetupGridDesign()
        {
            dgvMonAn.ReadOnly = true;
            dgvMonAn.AllowUserToAddRows = false;
            dgvMonAn.AllowUserToDeleteRows = false;
            dgvMonAn.AllowUserToResizeColumns = true;
            dgvMonAn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonAn.ScrollBars = ScrollBars.Both;
            dgvMonAn.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonAn.MultiSelect = false;
            dgvMonAn.DoubleClick += (s, e) => {
                if (dgvMonAn.SelectedRows.Count > 0)
                {
                    btnSua_Click(s, e);
                }
            };
        }

        private async void MonAnForm_Load(object sender, EventArgs e)
        {
            try
            {
                dgvMonAn.SelectionChanged += (s, ev) => UpdateButtonState();
                dgvMonAn.CellFormatting += dgvMonAn_CellFormatting;
                await LoadLoaiMon();
                await LoadMonAn();
                _refreshTimer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu. Vui lòng kiểm tra API Server.\nChi tiết: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadLoaiMon()
        {
            try
            {
                _allLoaiMon = await _loaiMonService.GetAllAsync() ?? new List<LoaiMonDto>();
                var loaiMonList = new List<LoaiMonDto>(_allLoaiMon);
                loaiMonList.Insert(0, new LoaiMonDto { MaLoaiMon = "", TenLoaiMon = "Tất cả loại món" });

                cboLoaiMon.DataSource = loaiMonList;
                cboLoaiMon.DisplayMember = "TenLoaiMon";
                cboLoaiMon.ValueMember = "MaLoaiMon";
            }
            catch { }
        }

        private async Task LoadMonAn(string selectId = null)
        {
            _allMonAn = await _monAnService.GetAllAsync() ?? new List<MonAnDto>();
            UpdateKpis();
            FilterData(selectId, preserveScroll: !string.IsNullOrEmpty(selectId));
        }

        private async Task LoadMonAnSilently()
        {
            if (_isRefreshing || IsDisposed) return;
            // Vẫn làm mới khi đang gõ tìm: lọc lại giữ nguyên từ khóa và dòng đang chọn, không lấy focus khỏi ô tìm

            _isRefreshing = true;
            try
            {
                var fresh = await _monAnService.GetAllAsync();
                if (fresh != null && !IsDisposed)
                {
                    // Smart Refresh: Chỉ cập nhật giao diện khi dữ liệu thực sự có sự thay đổi
                    if (!HasMonAnChanged(_allMonAn, fresh))
                    {
                        return; // Dữ liệu giống hệt -> giữ nguyên 100% giao diện và thanh cuộn
                    }

                    _allMonAn = fresh;
                    UpdateKpis();
                    FilterData(preserveScroll: true);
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

        private bool HasMonAnChanged(List<MonAnDto> oldList, List<MonAnDto> newList)
        {
            if (oldList == null || newList == null) return true;
            if (oldList.Count != newList.Count) return true;
            for (int i = 0; i < oldList.Count; i++)
            {
                var a = oldList[i];
                var b = newList[i];
                if (a.MaMonAn != b.MaMonAn ||
                    a.TenMonAn != b.TenMonAn ||
                    a.SoLuongTon != b.SoLuongTon ||
                    a.Gia != b.Gia ||
                    a.GiaVonUocTinh != b.GiaVonUocTinh ||
                    a.TrangThaiRaw != b.TrangThaiRaw ||
                    a.MaLoaiMon != b.MaLoaiMon)
                {
                    return true;
                }
            }
            return false;
        }

        private void UpdateKpis()
        {
            int tong = _allMonAn.Count;
            int ngungKd = _allMonAn.Count(m => m.TrangThaiRaw == "Discontinued" || m.TrangThaiRaw == "Inactive");
            int hetHang = _allMonAn.Count(m => (m.TrangThaiRaw != "Discontinued" && m.TrangThaiRaw != "Inactive") && (m.SoLuongTon <= 0 || m.TrangThaiRaw == "OutOfStock"));
            int dangKd = _allMonAn.Count(m => (m.TrangThaiRaw != "Discontinued" && m.TrangThaiRaw != "Inactive") && m.SoLuongTon > 0 && m.TrangThaiRaw != "OutOfStock");

            lblKpiTongMon.Text = $"{tong} món";
            lblKpiKinhDoanh.Text = $"{dangKd} món";
            lblKpiHetHang.Text = $"{hetHang} món";
            lblKpiNgungKD.Text = $"{ngungKd} món";
        }

        private void FilterData(string selectId = null, bool preserveScroll = false)
        {
            var keyword = (txtTimKiem.Text ?? "").Trim();
            int[] loaiIndices = null, trangThaiIndices = null, mucGiaIndices = null;
            if (_multiFilters != null)
            {
                _multiFilters.TryGetValue(cboLoaiMon, out loaiIndices);
                _multiFilters.TryGetValue(cboTrangThai, out trangThaiIndices);
                _multiFilters.TryGetValue(_cboMucGia, out mucGiaIndices);
            }

            var selectedMaLoais = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (loaiIndices != null)
            {
                foreach (int idx in loaiIndices)
                {
                    if (idx > 0 && idx < cboLoaiMon.Items.Count && cboLoaiMon.Items[idx] is LoaiMonDto lm && !string.IsNullOrEmpty(lm.MaLoaiMon))
                        selectedMaLoais.Add(lm.MaLoaiMon);
                }
            }
            var selectedTrangThais = new HashSet<string>();
            if (trangThaiIndices != null)
            {
                foreach (int idx in trangThaiIndices)
                {
                    if (idx > 0 && idx < cboTrangThai.Items.Count)
                        selectedTrangThais.Add(cboTrangThai.GetItemText(cboTrangThai.Items[idx]));
                }
            }
            var selectedMucGias = mucGiaIndices != null ? mucGiaIndices.Where(i => i > 0).ToArray() : new int[0];

            bool hasLoai = selectedMaLoais.Count > 0;
            bool hasTrangThai = selectedTrangThais.Count > 0;
            bool hasMucGia = selectedMucGias.Length > 0;
            bool anyGroupFilter = hasLoai || hasTrangThai || hasMucGia;

            var filtered = _allMonAn.Where(m => {
                if (!_scopes.Matches(keyword, m)) return false;

                if (!anyGroupFilter) return true;

                bool isNgungKd = m.TrangThaiRaw == "Discontinued" || m.TrangThaiRaw == "Inactive";
                bool isHetHang = !isNgungKd && (m.SoLuongTon <= 0 || m.TrangThaiRaw == "OutOfStock");
                bool isSapHet = !isNgungKd && !isHetHang && m.SoLuongTon <= 5;
                bool isDangKd = !isNgungKd && !isHetHang;

                bool matchLoai = !hasLoai || (!string.IsNullOrEmpty(m.MaLoaiMon) && selectedMaLoais.Contains(m.MaLoaiMon));
                bool matchStatus = !hasTrangThai || (
                    (selectedTrangThais.Contains("Đang kinh doanh") && isDangKd) ||
                    (selectedTrangThais.Contains("Sắp hết hàng (≤ 5 suất)") && isSapHet) ||
                    (selectedTrangThais.Contains("Hết hàng") && isHetHang) ||
                    (selectedTrangThais.Contains("Ngừng kinh doanh") && isNgungKd)
                );
                bool matchPrice = !hasMucGia || selectedMucGias.Any(idx => LocDuLieu.TrongKhungGia(idx, m.Gia));

                if (_filterOrMode)
                {
                    return (hasLoai && matchLoai) || (hasTrangThai && matchStatus) || (hasMucGia && matchPrice);
                }
                return matchLoai && matchStatus && matchPrice;
            }).OrderByDescending(m => LocDuLieu.SoTrongMa(m.MaMonAn)).ThenByDescending(m => m.MaMonAn).ToList();

            // Lưu lại vị trí cuộn ngang (X), vị trí cuộn dọc (Y), và dòng đang chọn
            int verticalScroll = -1;
            int horizontalOffset = 0;
            string selectedMa = selectId;
            if (preserveScroll || string.IsNullOrEmpty(selectId))
            {
                try { verticalScroll = dgvMonAn.FirstDisplayedScrollingRowIndex; } catch { }
                try { horizontalOffset = dgvMonAn.HorizontalScrollingOffset; } catch { }
                if (string.IsNullOrEmpty(selectedMa) && dgvMonAn.CurrentRow?.DataBoundItem is MonAnDto cur)
                {
                    selectedMa = cur.MaMonAn;
                }
            }

            dgvMonAn.DataSource = null;
            dgvMonAn.DataSource = filtered;
            dgvMonAn.ReadOnly = true;
            dgvMonAn.AllowUserToResizeColumns = true;
            dgvMonAn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonAn.ScrollBars = ScrollBars.Both;

            lblDemSoLuong.Text = $"Hiển thị: {filtered.Count}/{_allMonAn.Count} món";

            if (dgvMonAn.Columns["MaMonAn"] != null)
            {
                dgvMonAn.Columns["MaMonAn"].HeaderText = "Mã Món";
                dgvMonAn.Columns["MaMonAn"].Width = 95;
                dgvMonAn.Columns["MaMonAn"].MinimumWidth = 90;
                dgvMonAn.Columns["MaMonAn"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvMonAn.Columns["MaMonAn"].DisplayIndex = 0;

                dgvMonAn.Columns["TenMonAn"].HeaderText = "Tên Món Ăn";
                dgvMonAn.Columns["TenMonAn"].Width = 220;
                dgvMonAn.Columns["TenMonAn"].MinimumWidth = 170;
                dgvMonAn.Columns["TenMonAn"].DisplayIndex = 1;

                dgvMonAn.Columns["Gia"].HeaderText = "Giá Bán";
                dgvMonAn.Columns["Gia"].Width = 110;
                dgvMonAn.Columns["Gia"].MinimumWidth = 100;
                dgvMonAn.Columns["Gia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvMonAn.Columns["Gia"].DisplayIndex = 2;

                if (dgvMonAn.Columns["GiaVonUocTinh"] != null)
                {
                    dgvMonAn.Columns["GiaVonUocTinh"].HeaderText = "Giá Vốn";
                    dgvMonAn.Columns["GiaVonUocTinh"].Width = 110;
                    dgvMonAn.Columns["GiaVonUocTinh"].MinimumWidth = 100;
                    dgvMonAn.Columns["GiaVonUocTinh"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvMonAn.Columns["GiaVonUocTinh"].Visible = true;
                    dgvMonAn.Columns["GiaVonUocTinh"].DisplayIndex = 3;
                }

                dgvMonAn.Columns["SoLuongTon"].HeaderText = "Khả Dụng";
                dgvMonAn.Columns["SoLuongTon"].Width = 110;
                dgvMonAn.Columns["SoLuongTon"].MinimumWidth = 100;
                dgvMonAn.Columns["SoLuongTon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvMonAn.Columns["SoLuongTon"].Visible = true;
                dgvMonAn.Columns["SoLuongTon"].DisplayIndex = 4;

                dgvMonAn.Columns["MaLoaiMon"].HeaderText = "Loại Món";
                dgvMonAn.Columns["MaLoaiMon"].Width = 160;
                dgvMonAn.Columns["MaLoaiMon"].MinimumWidth = 140;
                dgvMonAn.Columns["MaLoaiMon"].DisplayIndex = 5;

                dgvMonAn.Columns["TrangThaiRaw"].HeaderText = "Trạng Thái";
                dgvMonAn.Columns["TrangThaiRaw"].Width = 150;
                dgvMonAn.Columns["TrangThaiRaw"].MinimumWidth = 140;
                dgvMonAn.Columns["TrangThaiRaw"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvMonAn.Columns["TrangThaiRaw"].DisplayIndex = 6;

                if (dgvMonAn.Columns["MoTa"] != null)
                {
                    dgvMonAn.Columns["MoTa"].HeaderText = "Mô Tả / Ghi Chú";
                    dgvMonAn.Columns["MoTa"].Width = 200;
                    dgvMonAn.Columns["MoTa"].MinimumWidth = 120;
                    dgvMonAn.Columns["MoTa"].Visible = true;
                    dgvMonAn.Columns["MoTa"].DisplayIndex = 7;
                }

                if (dgvMonAn.Columns["TrangThai"] != null) dgvMonAn.Columns["TrangThai"].Visible = false;
                if (dgvMonAn.Columns["HinhAnhUrl"] != null) dgvMonAn.Columns["HinhAnhUrl"].Visible = false;
                if (dgvMonAn.Columns["TenLoaiMon"] != null) dgvMonAn.Columns["TenLoaiMon"].Visible = false;
                if (dgvMonAn.Columns["DinhLuong"] != null) dgvMonAn.Columns["DinhLuong"].Visible = false;
            }

            // Khôi phục vị trí dòng đang chọn
            if (!string.IsNullOrEmpty(selectedMa))
            {
                for (int i = 0; i < dgvMonAn.Rows.Count; i++)
                {
                    var item = dgvMonAn.Rows[i].DataBoundItem as MonAnDto;
                    if (item != null && item.MaMonAn == selectedMa)
                    {
                        dgvMonAn.Rows[i].Selected = true;
                        try { dgvMonAn.CurrentCell = dgvMonAn.Rows[i].Cells[0]; } catch { }
                        break;
                    }
                }
            }

            // Khôi phục vị trí cuộn dọc (Y) và cuộn ngang (X)
            if (verticalScroll >= 0 && verticalScroll < dgvMonAn.Rows.Count)
            {
                try { dgvMonAn.FirstDisplayedScrollingRowIndex = verticalScroll; } catch { }
            }
            if (horizontalOffset > 0)
            {
                try { dgvMonAn.HorizontalScrollingOffset = horizontalOffset; } catch { }
            }

            UpdateButtonState();
        }

        private static readonly Font FontBold9 = new Font("Segoe UI", 9F, FontStyle.Bold);
        private static readonly Font FontBold95 = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        private static readonly Font FontRegular9 = new Font("Segoe UI", 9F, FontStyle.Regular);

        private void dgvMonAn_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string colName = dgvMonAn.Columns[e.ColumnIndex].Name;

            // Mã món
            if (colName == "MaMonAn" && e.Value != null)
            {
                e.CellStyle.ForeColor = ThemeManager.Ink2;
                e.CellStyle.Font = FontBold9;
            }
            // Tên món
            else if (colName == "TenMonAn" && e.Value != null)
            {
                e.CellStyle.Font = FontBold95;
                e.CellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            }
            // Loại món (hiển thị tên loại thay vì mã)
            else if (colName == "MaLoaiMon" && e.Value != null)
            {
                string maLoai = e.Value.ToString();
                var found = _allLoaiMon.FirstOrDefault(x => x.MaLoaiMon == maLoai);
                if (found != null && !string.IsNullOrEmpty(found.TenLoaiMon))
                {
                    e.Value = found.TenLoaiMon;
                    e.FormattingApplied = true;
                }
                e.CellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            }
            // Đơn giá
            else if (colName == "Gia" && e.Value != null)
            {
                if (decimal.TryParse(e.Value.ToString(), out decimal gia))
                {
                    e.Value = $"{gia:N0} đ";
                    e.FormattingApplied = true;
                }
                e.CellStyle.Font = FontBold95;
                e.CellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            }
            // Giá vốn ước tính (COGS)
            else if (colName == "GiaVonUocTinh" && e.Value != null)
            {
                if (decimal.TryParse(e.Value.ToString(), out decimal giaVon))
                {
                    e.Value = $"{giaVon:N0} đ";
                    e.FormattingApplied = true;
                }
                e.CellStyle.Font = FontRegular9;
                e.CellStyle.ForeColor = Color.FromArgb(100, 116, 139);
            }
            // Số lượng tồn khả dụng (suất)
            else if (colName == "SoLuongTon" && e.Value != null)
            {
                if (int.TryParse(e.Value.ToString(), out int sl))
                {
                    if (sl <= 0)
                    {
                        e.Value = "0 (Hết NL)";
                        e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                        e.CellStyle.Font = FontBold9;
                    }
                    else if (sl <= 5)
                    {
                        e.Value = $"{sl} suất (Sắp hết)";
                        e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6);
                        e.CellStyle.Font = FontBold9;
                    }
                    else
                    {
                        e.Value = $"{sl} suất";
                        e.CellStyle.ForeColor = Color.FromArgb(5, 150, 105);
                        e.CellStyle.Font = FontBold9;
                    }
                    e.FormattingApplied = true;
                }
            }
            // Trạng thái
            else if (colName == "TrangThaiRaw" && e.Value != null)
            {
                string val = e.Value.ToString();
                if (val == "Discontinued" || val == "Inactive")
                {
                    e.Value = "● Ngừng kinh doanh";
                    e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                    e.CellStyle.Font = FontBold9;
                    e.FormattingApplied = true;
                }
                else if (val == "OutOfStock")
                {
                    e.Value = "● Hết hàng";
                    e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6);
                    e.CellStyle.Font = FontBold9;
                    e.FormattingApplied = true;
                }
                else
                {
                    e.Value = "● Đang kinh doanh";
                    e.CellStyle.ForeColor = Color.FromArgb(5, 150, 105);
                    e.CellStyle.Font = FontBold9;
                    e.FormattingApplied = true;
                }
            }
        }

        private void UpdateButtonState()
        {
            if (dgvMonAn.SelectedRows.Count > 0)
            {
                var monAn = dgvMonAn.SelectedRows[0].DataBoundItem as MonAnDto;
                if (monAn != null)
                {
                    btnSua.Enabled = true;
                    btnNgungKinhDoanh.Enabled = true;
                    if (_btnXoaMon != null) _btnXoaMon.Enabled = true;

                    bool isNgungKinhDoanh = monAn.TrangThaiRaw == "Discontinued" || monAn.TrangThaiRaw == "Inactive";
                    if (isNgungKinhDoanh)
                    {
                        btnNgungKinhDoanh.Text = "Kinh Doanh Lại";
                        btnNgungKinhDoanh.BackColor = Color.FromArgb(240, 253, 244);
                        btnNgungKinhDoanh.FlatAppearance.BorderColor = Color.FromArgb(187, 247, 208);
                        btnNgungKinhDoanh.ForeColor = Color.FromArgb(22, 163, 74);
                    }
                    else
                    {
                        btnNgungKinhDoanh.Text = "Ngừng Kinh Doanh";
                        btnNgungKinhDoanh.BackColor = Color.FromArgb(254, 242, 242);
                        btnNgungKinhDoanh.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
                        btnNgungKinhDoanh.ForeColor = Color.FromArgb(220, 38, 38);
                    }

                    string catName = _allLoaiMon.FirstOrDefault(x => x.MaLoaiMon == monAn.MaLoaiMon)?.TenLoaiMon ?? monAn.MaLoaiMon;
                    lblSelectionInfo.Text = $"Đang chọn: {monAn.TenMonAn} ({monAn.MaMonAn})  ·  Loại: {catName}  ·  Giá bán: {monAn.Gia:N0} đ  ·  Giá vốn: {monAn.GiaVonUocTinh:N0} đ  ·  Khả dụng: {monAn.SoLuongTon} suất";
                    return;
                }
            }

            btnSua.Enabled = false;
            btnNgungKinhDoanh.Enabled = false;
            if (_btnXoaMon != null) _btnXoaMon.Enabled = false;
            btnNgungKinhDoanh.Text = "Ngừng Kinh Doanh";
            btnNgungKinhDoanh.BackColor = Color.FromArgb(241, 245, 249);
            btnNgungKinhDoanh.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnNgungKinhDoanh.ForeColor = Color.FromArgb(148, 163, 184);
            lblSelectionInfo.Text = "Chưa chọn món ăn nào trên bảng";
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            Debounce.Run(txtTimKiem, () => FilterData());
        }

        private void cboLoaiMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterData();
        }

        private void cboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterData();
        }

        private async void btnLamMoi_Click(object sender, EventArgs e)
        {
            btnLamMoi.Enabled = false;
            try
            {
                await LoadLoaiMon();
                await LoadMonAn();
            }
            finally
            {
                btnLamMoi.Enabled = true;
            }
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            var dialog = new MonAnDialog();
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                await LoadMonAn();
            }
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvMonAn.SelectedRows.Count > 0)
            {
                var monAn = (MonAnDto)dgvMonAn.SelectedRows[0].DataBoundItem;
                var dialog = new MonAnDialog(monAn);
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadMonAn(monAn.MaMonAn);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn món ăn để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnNgungKinhDoanh_Click(object sender, EventArgs e)
        {
            if (dgvMonAn.SelectedRows.Count > 0)
            {
                var monAn = (MonAnDto)dgvMonAn.SelectedRows[0].DataBoundItem;
                bool isNgungKinhDoanh = monAn.TrangThaiRaw == "Discontinued" || monAn.TrangThaiRaw == "Inactive";
                string thaoTac = isNgungKinhDoanh ? "kinh doanh trở lại" : "ngừng kinh doanh";

                if (MessageBox.Show($"Bạn có chắc chắn muốn {thaoTac} món '{monAn.TenMonAn}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (isNgungKinhDoanh)
                    {
                        monAn.TrangThaiRaw = monAn.SoLuongTon > 0 ? "InStock" : "OutOfStock";
                    }
                    else
                    {
                        monAn.TrangThaiRaw = "Discontinued";
                    }

                    var result = await _monAnService.UpdateAsync(monAn.MaMonAn, monAn);
                    if (result.Success)
                    {
                        MessageBox.Show($"Đã {thaoTac} món ăn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadMonAn(monAn.MaMonAn);
                    }
                    else
                    {
                        MessageBox.Show(result.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn món ăn cần cập nhật trạng thái.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnLoaiMon_Click(object sender, EventArgs e)
        {
            using (var form = new LoaiMonForm())
            {
                form.ShowDialog(this);
                await LoadLoaiMon();
                await LoadMonAn();
            }
        }

        private async void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (dgvMonAn.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn món ăn cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var monAn = (MonAnDto)dgvMonAn.SelectedRows[0].DataBoundItem;
            if (monAn == null) return;

            // Xác nhận bước 1
            string msg1 = $"Bạn có chắc chắn muốn xóa món ăn \"{monAn.TenMonAn}\" ({monAn.MaMonAn}) không?\n\n"
                + "Lưu ý: Nếu món đã phát sinh hóa đơn bán hàng hoặc đánh giá, hệ thống sẽ tự động chuyển sang trạng thái 'Ngừng kinh doanh' để bảo toàn dữ liệu lịch sử.";
            if (MessageBox.Show(msg1, "Xác nhận xóa món ăn (Bước 1/2)", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            // Xác nhận bước 2 (Double confirmation)
            string msg2 = $"XÁC NHẬN LẦN CUỐI:\n"
                + $"Nếu món ăn \"{monAn.TenMonAn}\" chưa từng phát sinh dữ liệu, món sẽ bị XÓA VĨNH VIỄN khỏi hệ thống và không thể hoàn tác!\n\n"
                + "Bạn có chắc chắn muốn tiếp tục thực hiện không?";
            if (MessageBox.Show(msg2, "Cảnh báo xóa vĩnh viễn (Bước 2/2)", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            _btnXoaMon.Enabled = false;
            try
            {
                var result = await _monAnService.DeleteAsync(monAn.MaMonAn);
                if (result.Success)
                {
                    MessageBox.Show(result.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadMonAn();
                }
                else
                {
                    MessageBox.Show(result.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _btnXoaMon.Enabled = true;
            }
        }
    }
}