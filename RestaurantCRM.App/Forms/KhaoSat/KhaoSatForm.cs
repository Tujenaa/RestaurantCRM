using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.App.Controls;
using RestaurantCRM.App.Models.KhaoSat;
using RestaurantCRM.App.Helpers;
using RestaurantCRM.App.Services;

namespace RestaurantCRM.App.Forms.KhaoSat
{
    /// <summary>
    /// Quản trị khảo sát: danh sách, tìm kiếm, lọc trạng thái; tạo / sửa khảo sát và câu hỏi;
    /// xem trước như khách hàng thấy; mở / đóng khảo sát; xem thống kê kết quả; xóa khảo sát chưa có phiếu.
    /// </summary>
    public partial class KhaoSatForm : Form
    {
        private readonly KhaoSatService _service = new KhaoSatService();
        private List<KhaoSatDto> _all = new List<KhaoSatDto>();

        // "Tìm theo" (mặc định: tất cả)
        private readonly SearchScopes<KhaoSatDto> _scopes = new SearchScopes<KhaoSatDto>("KhaoSat")
            .AddAll("Tìm mã, tiêu đề khảo sát, người tạo...", k => new[] { k.DoiTuongHienThi })
            .Add("Tiêu đề", "Tiêu đề", "Tìm theo tiêu đề khảo sát...", k => new[] { k.TieuDe })
            .Add("Mã khảo sát", "Mã", "Tìm theo mã khảo sát...", k => new[] { k.MaKhaoSat })
            .Add("Người tạo", "Người tạo", "Tìm theo người tạo...", k => new[] { k.NguoiTao, k.MaNhanVien });
        private bool _loading;
        private readonly MultiFilterState _filters = new MultiFilterState();

        private readonly DataGridView _grid = new DataGridView();
        private readonly TextBox _txtSearch = new TextBox();
        private readonly ComboBox _cboTrangThai = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _cboDoiTuong = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Label _lblCount = new Label();
        private readonly Label _lblFooter = new Label();
        private readonly Label _kTong = new Label { Text = "Tổng khảo sát: —" };
        private readonly Label _kMo = new Label { Text = "Đang mở: —" };
        private readonly Label _kNhap = new Label { Text = "Bản nháp: —" };
        private readonly Label _kPhieu = new Label { Text = "Phiếu trả lời: —" };
        private readonly Button _btnThem = new Button { Text = "Tạo khảo sát" };
        private readonly Button _btnLamMoi = new Button { Text = "Làm mới" };
        private readonly Button _btnSoThich = new Button { Text = "Hồ sơ sở thích" };
        private readonly Button _btnSua = new Button { Text = "Sửa & câu hỏi" };
        private readonly Button _btnXemTruoc = new Button { Text = "Xem trước" };
        private readonly Button _btnDoiTuong = new Button { Text = "Đối tượng" };
        private readonly Button _btnMoDong = new Button { Text = "Mở khảo sát" };
        private readonly Button _btnThongKe = new Button { Text = "Thống kê" };
        private readonly Button _btnXoa = new Button { Text = "Xóa" };

        public KhaoSatForm()
        {
            InitializeComponent();
            Text = "Khảo sát";
            _scopes.Changed += (s, e) => ApplyFilter();
            Size = new Size(1180, 720);
            Font = new Font(ThemeManager.FontFamily, 9.5F);
            StartPosition = FormStartPosition.CenterParent;

            BuildGrid();
            _cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Nháp", "Đang mở", "Đã đóng" });
            _cboTrangThai.SelectedIndex = 0;
            _cboDoiTuong.Items.AddRange(new object[] { "Tất cả", "Tất cả KH (Công khai)", "Khách cụ thể" });
            _cboDoiTuong.SelectedIndex = 0;

            PageKit.BuildListPage(this, new ListPageSpec
            {
                Title = new Label { Text = "Khảo sát" },
                Subtitle = new Label { Text = "Tạo bộ câu hỏi, mở cho khách trả lời và theo dõi kết quả." },
                PrimaryActions = new[] { _btnThem },
                HeaderActions = new Control[] { _btnSoThich, _btnLamMoi },
                KpiLabels = new[] { _kTong, _kMo, _kNhap, _kPhieu },
                Search = _txtSearch,
                SearchPlaceholder = "Tìm mã, tiêu đề khảo sát, người tạo...",
                SearchScopes = _scopes,
                Filters = new[]
                {
                    new FilterSpec(_cboTrangThai, new Label { Text = "Trạng thái" }),
                    new FilterSpec(_cboDoiTuong, new Label { Text = "Đối tượng" })
                },
                MultiSelectFilters = true,
                OnFilterChanged = (sel, isOr) => { _filters.Update(sel, isOr); ApplyFilter(); },
                CountLabel = _lblCount,
                Grid = _grid,
                SecondaryActions = new[] { _btnSua, _btnDoiTuong, _btnXemTruoc, _btnMoDong, _btnThongKe },
                DangerActions = new[] { _btnXoa },
                FooterInfo = _lblFooter
            });

            _txtSearch.TextChanged += (s, e) => Debounce.Run(_txtSearch, () => ApplyFilter());
            _cboTrangThai.SelectedIndexChanged += (s, e) => ApplyFilter();
            _cboDoiTuong.SelectedIndexChanged += (s, e) => ApplyFilter();
            _grid.SelectionChanged += (s, e) => UpdateSelectionUi();
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Sua(); };
            _grid.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.Handled = true; Sua(); }
                else if (e.KeyCode == Keys.Delete) { e.Handled = true; Xoa(); }
            };

            _btnThem.Click += (s, e) => TaoMoi();
            _btnLamMoi.Click += async (s, e) => await LoadDataAsync();
            _btnSoThich.Click += async (s, e) => await MoHoSoSoThichAsync();
            _btnSua.Click += (s, e) => Sua();
            _btnXemTruoc.Click += (s, e) => XemTruoc();
            _btnDoiTuong.Click += (s, e) => DoiTuong();
            _btnMoDong.Click += (s, e) => MoDong();
            _btnThongKe.Click += (s, e) => ThongKe();
            _btnXoa.Click += (s, e) => Xoa();

            UpdateSelectionUi();
            Load += async (s, e) => await LoadDataAsync();
        }

        private void BuildGrid()
        {
            var g = _grid;
            g.AllowUserToAddRows = false; g.AllowUserToDeleteRows = false; g.AllowUserToResizeRows = false;
            g.ReadOnly = true; g.MultiSelect = false; g.RowHeadersVisible = false; g.AutoGenerateColumns = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AddCol("Ma", "Mã KS", 80);
            AddCol("TieuDe", "Tiêu đề", 320);
            AddCol("SoCauHoi", "Số câu hỏi", 90, DataGridViewContentAlignment.MiddleRight);
            AddCol("SoPhieu", "Phiếu trả lời", 100, DataGridViewContentAlignment.MiddleRight);
            AddCol("DoiTuong", "Đối tượng", 110);
            AddCol("NguoiTao", "Người tạo", 150);
            AddCol("NgayTao", "Ngày tạo", 100).DefaultCellStyle.Format = "dd/MM/yyyy";
            AddCol("TrangThai", "Trạng thái", 110);
        }

        private DataGridViewColumn AddCol(string name, string header, int width, DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
        {
            var c = new DataGridViewTextBoxColumn { Name = name, HeaderText = header, Width = width, SortMode = DataGridViewColumnSortMode.Automatic };
            c.DefaultCellStyle.Alignment = align;
            _grid.Columns.Add(c);
            return c;
        }

        // ── Dữ liệu ──────────────────────────────────────────────────────────

        public async Task LoadDataAsync(string chonMa = null)
        {
            if (_loading) return;
            _loading = true;
            _btnLamMoi.Enabled = false;
            _lblCount.Text = "Đang tải...";
            if (chonMa == null) chonMa = SelectedDto()?.MaKhaoSat;
            try
            {
                _all = await _service.GetAllAsync();
                if (IsDisposed) return; // form đã đóng trong lúc chờ API
                _kTong.Text = "Tổng khảo sát: " + _all.Count.ToString("N0");
                _kMo.Text = "Đang mở: " + _all.Count(k => k.DangMo).ToString("N0");
                _kNhap.Text = "Bản nháp: " + _all.Count(k => k.LaNhap).ToString("N0");
                _kPhieu.Text = "Phiếu trả lời: " + _all.Sum(k => k.SoNguoiTraLoi).ToString("N0");
                ApplyFilter(chonMa);
            }
            catch (ApiException ex)
            {
                if (IsDisposed) return;
                _lblCount.Text = "Không tải được dữ liệu";
                Notify.Error(this, ex.Message, "Lỗi tải danh sách khảo sát");
            }
            finally
            {
                _loading = false;
                if (!IsDisposed) _btnLamMoi.Enabled = true;
            }
        }

        private void ApplyFilter(string chonMa = null)
        {
            if (chonMa == null) chonMa = SelectedDto()?.MaKhaoSat;
            string q = (_txtSearch.Text ?? "").Trim();
            var tts = _filters.Texts(_cboTrangThai);
            var dts = _filters.Indices(_cboDoiTuong);

            var list = _all.Where(k =>
            {
                if (!_scopes.Matches(q, k)) return false;
                bool matchTt = tts.Count == 0 || (!string.IsNullOrEmpty(k.TrangThaiHienThi) && tts.Contains(k.TrangThaiHienThi));
                bool matchDt = dts.Length == 0 || dts.Any(idx => (idx == 1 && k.SoDoiTuong <= 0) || (idx == 2 && k.SoDoiTuong > 0));
                return _filters.MatchesGroups((tts.Count > 0, matchTt), (dts.Length > 0, matchDt));
            }).ToList();

            _grid.SuspendLayout();
            _grid.Rows.Clear();
            int chon = -1;
            foreach (var k in list)
            {
                int i = _grid.Rows.Add(k.MaKhaoSat, k.TieuDe, k.SoCauHoi, k.SoNguoiTraLoi, k.DoiTuongHienThi,
                    string.IsNullOrWhiteSpace(k.NguoiTao) ? (k.MaNhanVien ?? "—") : k.NguoiTao, (object)k.NgayTao, k.TrangThaiHienThi);
                _grid.Rows[i].Tag = k;
                if (k.MaKhaoSat == chonMa) chon = i;
            }
            _grid.ResumeLayout();
            _grid.ClearSelection();
            if (chon >= 0)
            {
                _grid.Rows[chon].Selected = true;
                _grid.CurrentCell = _grid.Rows[chon].Cells[0];
            }
            _lblCount.Text = list.Count == _all.Count ? "Hiển thị " + list.Count + " khảo sát" : "Hiển thị " + list.Count + " / " + _all.Count + " khảo sát";
            UpdateSelectionUi();
        }

        private KhaoSatDto SelectedDto()
        {
            if (_grid.SelectedRows.Count == 0) return null;
            return _grid.SelectedRows[0].Tag as KhaoSatDto;
        }

        private void UpdateSelectionUi()
        {
            var k = SelectedDto();
            bool has = k != null;
            foreach (var b in new[] { _btnSua, _btnDoiTuong, _btnXemTruoc, _btnMoDong, _btnThongKe, _btnXoa }) b.Enabled = has;
            _btnMoDong.Text = has && k.DangMo ? "Đóng khảo sát" : "Mở khảo sát";
            _lblFooter.Text = has
                ? k.TieuDe + " · " + k.SoCauHoi + " câu hỏi · " + k.SoNguoiTraLoi + " phiếu · Đối tượng: " + k.DoiTuongHienThi.ToLowerInvariant()
                : "Chọn một khảo sát để thao tác";
        }

        // ── Thao tác ─────────────────────────────────────────────────────────

        private async void TaoMoi()
        {
            using (var dlg = new KhaoSatDialog(null))
            {
                Notify.ShowDialog(dlg, this);
                if (dlg.DataChanged) await LoadDataAsync(dlg.MaKhaoSat);
            }
        }

        private async void Sua()
        {
            var k = SelectedDto();
            if (k == null) return;
            using (var dlg = new KhaoSatDialog(k.MaKhaoSat))
            {
                Notify.ShowDialog(dlg, this);
                if (dlg.DataChanged) await LoadDataAsync(k.MaKhaoSat);
            }
        }

        /// <summary>
        /// Mở màn hình sửa danh mục "Hồ sơ sở thích" (bộ khảo sát đặc biệt, không nằm trong danh sách).
        /// Chưa có thì hỏi rồi tạo (R1).
        /// </summary>
        private async Task MoHoSoSoThichAsync()
        {
            _btnSoThich.Enabled = false;
            try
            {
                string ma = await _service.GetMaBoSoThichAsync();
                if (IsDisposed) return;
                if (ma == null)
                {
                    if (!Notify.Confirm(this, "Chưa có \"Hồ sơ sở thích\".\n\nTạo hồ sơ để khách tự khai báo khẩu vị, chế độ ăn, món yêu thích, dị ứng...? "
                        + "Hồ sơ luôn mở cho mọi khách và không nằm trong danh sách khảo sát.", "Tạo hồ sơ sở thích")) return;
                    var r = await _service.CreateBoSoThichAsync(UserSession.CurrentUserId);
                    if (IsDisposed) return;
                    if (!r.Success) { Notify.Error(this, r.Message); return; }
                    ma = r.Field("maKhaoSat");
                    if (string.IsNullOrWhiteSpace(ma)) return;
                }
                using (var dlg = new KhaoSatDialog(ma)) Notify.ShowDialog(dlg, this);
            }
            catch (ApiException ex) { if (!IsDisposed) Notify.Error(this, ex.Message); }
            finally { if (!IsDisposed) _btnSoThich.Enabled = true; }
        }

        private async void XemTruoc()
        {
            var k = SelectedDto();
            if (k == null) return;
            try
            {
                var ct = await _service.GetByIdAsync(k.MaKhaoSat);
                if (IsDisposed || ct == null) return;
                using (var dlg = new KhaoSatXemTruocDialog(ct)) Notify.ShowDialog(dlg, this);
            }
            catch (ApiException ex) { Notify.Error(this, ex.Message); }
        }

        private async void DoiTuong()
        {
            var k = SelectedDto();
            if (k == null) return;
            using (var dlg = new DoiTuongKhaoSatDialog(k.MaKhaoSat, k.TieuDe, k.DaDong))
            {
                Notify.ShowDialog(dlg, this);
                if (dlg.DataChanged) await LoadDataAsync(k.MaKhaoSat);
            }
        }

        private async void MoDong()
        {
            var k = SelectedDto();
            if (k == null) return;
            bool mo = !k.DangMo;
            string hoi = mo
                ? "Mở khảo sát \"" + k.TieuDe + "\"?\n"
                  + (k.SoDoiTuong > 0
                      ? k.SoDoiTuong + " khách hàng được chọn sẽ thấy và trả lời được khảo sát trên website."
                      : "Tất cả khách hàng sẽ thấy và trả lời được khảo sát trên website.")
                : "Đóng khảo sát \"" + k.TieuDe + "\"?\nKhách hàng sẽ không gửi thêm câu trả lời được. Kết quả đã thu vẫn được giữ.";
            if (!Notify.Confirm(this, hoi, mo ? "Mở khảo sát" : "Đóng khảo sát")) return;

            _btnMoDong.Enabled = false;
            var r = await _service.SetStatusAsync(k.MaKhaoSat, mo ? KhaoSatConst.DangMo : KhaoSatConst.DaDong);
            if (IsDisposed) return;
            if (!r.Success) { _btnMoDong.Enabled = true; Notify.Error(this, r.Message, mo ? "Chưa mở được khảo sát" : "Không đóng được khảo sát"); return; }
            await LoadDataAsync(k.MaKhaoSat);
        }

        private void ThongKe()
        {
            var k = SelectedDto();
            if (k == null) return;
            using (var dlg = new ThongKeKhaoSatForm(k.MaKhaoSat, k.TieuDe)) Notify.ShowDialog(dlg, this);
        }

        private async void Xoa()
        {
            var k = SelectedDto();
            if (k == null) return;
            if (k.SoNguoiTraLoi > 0)
            {
                if (k.TrangThai == KhaoSatConst.DaDong)
                {
                    Notify.Info(this, "Khảo sát \"" + k.TieuDe + "\" đã ở trạng thái Đóng và có " + k.SoNguoiTraLoi + " phiếu trả lời. Hệ thống bảo lưu toàn bộ dữ liệu để phục vụ thống kê báo cáo.");
                    return;
                }

                string msgDong = "Khảo sát \"" + k.TieuDe + "\" đã có " + k.SoNguoiTraLoi + " phiếu trả lời.\n\n"
                    + "Để bảo toàn dữ liệu thống kê, hệ thống sẽ thực hiện Đóng khảo sát.\n"
                    + "Bạn có muốn Đóng khảo sát này lại không?";
                if (!Notify.Confirm(this, msgDong, "Đóng khảo sát", true)) return;

                _btnXoa.Enabled = false;
                var rDong = await _service.DeleteAsync(k.MaKhaoSat);
                if (IsDisposed) return;
                if (!rDong.Success) { _btnXoa.Enabled = true; Notify.Error(this, rDong.Message); return; }
                Notify.Info(this, rDong.Message ?? "Đã đóng khảo sát thành công.");
                await LoadDataAsync(k.MaKhaoSat);
                return;
            }

            // Bước 1
            if (!Notify.Confirm(this, "Bạn có chắc chắn muốn xóa khảo sát \"" + k.TieuDe + "\" cùng toàn bộ câu hỏi và tùy chọn?", "Xác nhận xóa khảo sát (Bước 1/2)", false)) return;

            // Bước 2 (Double confirmation)
            string msgHard2 = "XÁC NHẬN LẦN CUỐI:\n"
                + "Thao tác này sẽ XÓA VĨNH VIỄN khảo sát \"" + k.TieuDe + "\" khỏi cơ sở dữ liệu và KHÔNG THỂ HOÀN TÁC!\n\n"
                + "Bạn có CHẮC CHẮN muốn xóa vĩnh viễn không?";
            if (!Notify.Confirm(this, msgHard2, "Cảnh báo xóa vĩnh viễn (Bước 2/2)", true)) return;

            _btnXoa.Enabled = false;
            var r = await _service.DeleteAsync(k.MaKhaoSat);
            if (IsDisposed) return;
            if (!r.Success) { _btnXoa.Enabled = true; Notify.Error(this, r.Message); return; }
            Notify.Info(this, r.Message ?? "Đã xóa vĩnh viễn khảo sát.");
            await LoadDataAsync();
        }
    }
}