using RestaurantCRM.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Forms.Kho;
using RestaurantCRM.AdminApp.Helpers;
using RestaurantCRM.AdminApp.Models;
using RestaurantCRM.AdminApp.Services;

namespace RestaurantCRM.AdminApp.Forms.NhaCungCap {
    public partial class PhieuNhapDialog : Form {
        private readonly PhieuNhapService _pnService;
        private readonly NhaCungCapService _nccService;
        private readonly NguyenLieuService _nguyenLieuService;

        private List<NguyenLieuDto> _allNguyenLieu = new List<NguyenLieuDto>();
        private List<ChiTietPhieuNhapDto> _items = new List<ChiTietPhieuNhapDto>();
        private readonly string _initialMaNL;

        public PhieuNhapDialog(string defaultMaNguyenLieu = null) {
            InitializeComponent();
            _initialMaNL = defaultMaNguyenLieu;
            var httpClient = ApiHttp.Create();
            _pnService = new PhieuNhapService(httpClient);
            _nccService = new NhaCungCapService(httpClient);
            _nguyenLieuService = new NguyenLieuService(httpClient);

            dgvChiTiet.AutoGenerateColumns = false;
            UiStyler.EnableAutoComplete(cboNhaCungCap);
            UiStyler.EnableAutoComplete(cboMonAn);
            cboMonAn.SelectedIndexChanged += CboMonAn_SelectedIndexChanged;

            numSoLuong.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Enter) {
                    numDonGiaNhap.Focus();
                    e.SuppressKeyPress = true;
                }
            };
            numDonGiaNhap.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Enter) {
                    btnThemChiTiet_Click(s, e);
                    e.SuppressKeyPress = true;
                }
            };
            dgvChiTiet.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Delete) {
                    btnXoaChiTiet_Click(s, e);
                    e.Handled = true;
                }
            };

            UiStyler.Apply(this);
        }

        private void CboMonAn_SelectedIndexChanged(object sender, EventArgs e) {
            var selected = cboMonAn.SelectedItem as NguyenLieuDto;
            if (selected != null) {
                lblSoLuong.Text = !string.IsNullOrEmpty(selected.DonViTinh) ? $"Số lượng ({selected.DonViTinh}) (*):" : "Số lượng (*):";
                CapNhatCheDoSoLuong(selected.DonViTinh);
                if (selected.GiaNhapGanNhat > 0) {
                    numDonGiaNhap.Value = Math.Min(numDonGiaNhap.Maximum, selected.GiaNhapGanNhat);
                }
            } else {
                lblSoLuong.Text = "Số lượng (*):";
                CapNhatCheDoSoLuong(null);
            }
        }

        private void CapNhatCheDoSoLuong(string donViTinh) {
            if (DonViTinhHelper.ChoPhepSoLe(donViTinh)) {
                numSoLuong.DecimalPlaces = 2;
                numSoLuong.Minimum = 0.01m;
                numSoLuong.Increment = 0.5m;
            } else {
                decimal val = numSoLuong.Value;
                if (val != Math.Truncate(val) || val < 1m) {
                    numSoLuong.Value = Math.Max(1m, Math.Truncate(val));
                }
                numSoLuong.DecimalPlaces = 0;
                numSoLuong.Minimum = 1m;
                numSoLuong.Increment = 1m;
            }
        }

        private async void PhieuNhapDialog_Load(object sender, EventArgs e) {
            string staffName = UserSession.CurrentDisplayName ?? UserSession.CurrentUsername ?? "Nhân viên";
            string staffId = UserSession.CurrentUserId ?? UserSession.CurrentUsername ?? "";
            lblNhanVienLap.Text = !string.IsNullOrEmpty(staffId) ? $"Nhân viên: {staffName} ({staffId})" : $"Nhân viên: {staffName}";

            await LoadDropdowns();
            UpdateGrid();
        }

        private async Task LoadDropdowns() {
            try {
                // 1. Tải nhà cung cấp (chỉ lấy nhà cung cấp đang hoạt động, ẩn nhà cung cấp đã ẩn)
                var dsNCC = await _nccService.GetAllAsync("Active");
                var activeNCC = dsNCC.Where(x => x.IsActive).ToList();
                cboNhaCungCap.DataSource = activeNCC;
                cboNhaCungCap.DisplayMember = "TenNhaCungCap";
                cboNhaCungCap.ValueMember = "MaNhaCungCap";

                // 2. Tải danh mục nguyên vật liệu
                await ReloadNguyenLieuDropdown(_initialMaNL);
            } catch (Exception ex) {
                MessageBox.Show("Lỗi khi tải dữ liệu ban đầu: " + ex.Message, "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ReloadNguyenLieuDropdown(string selectedMaNL = null) {
            _allNguyenLieu = await _nguyenLieuService.GetAllAsync("Active") ?? new List<NguyenLieuDto>();
            cboMonAn.DataSource = null;
            cboMonAn.DisplayMember = "DisplayText";
            cboMonAn.ValueMember = "MaNguyenLieu";
            cboMonAn.DataSource = _allNguyenLieu;

            if (!string.IsNullOrEmpty(selectedMaNL)) {
                var found = _allNguyenLieu.FirstOrDefault(x => x.MaNguyenLieu == selectedMaNL);
                if (found != null) {
                    cboMonAn.SelectedItem = found;
                }
            }

            if (cboMonAn.SelectedItem is NguyenLieuDto current) {
                CapNhatCheDoSoLuong(current.DonViTinh);
                if (current.GiaNhapGanNhat > 0) {
                    numDonGiaNhap.Value = Math.Min(numDonGiaNhap.Maximum, current.GiaNhapGanNhat);
                }
            }
        }

        private void btnThemChiTiet_Click(object sender, EventArgs e) {
            var nl = cboMonAn.SelectedItem as NguyenLieuDto;
            if (nl == null) {
                MessageBox.Show("Vui lòng chọn nguyên vật liệu cần nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal soLuong = numSoLuong.Value;
            decimal donGia = numDonGiaNhap.Value;

            if (soLuong <= 0) {
                MessageBox.Show("Số lượng nhập phải lớn hơn 0.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (decimal.Round(soLuong, 2) != soLuong) {
                MessageBox.Show("Số lượng nhập tối đa 2 chữ số thập phân (ví dụ: 0,25 hoặc 2,5).", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numSoLuong.Focus();
                return;
            }

            // Đơn vị đo lường (kg, lít, g, ml...) được nhập số lẻ; đơn vị đếm/đóng gói bắt buộc số nguyên.
            // NumericUpDown chỉ làm tròn khi hiển thị, giá trị gõ "2,5" vẫn giữ nguyên nên phải kiểm tra lại.
            if (!DonViTinhHelper.ChoPhepSoLe(nl.DonViTinh) && soLuong != Math.Truncate(soLuong)) {
                MessageBox.Show($"Nguyên liệu '{nl.TenNguyenLieu}' (đơn vị '{nl.DonViTinh}') chỉ cho phép nhập số nguyên.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numSoLuong.Focus();
                return;
            }

            // Chỉ gộp khi cùng nguyên liệu VÀ cùng đơn giá; khác giá thì thêm dòng mới để thành tiền đúng
            var existing = _items.FirstOrDefault(x => x.MaNguyenLieu == nl.MaNguyenLieu && x.DonGiaNhap == donGia);
            if (existing != null) {
                if (existing.SoLuong + soLuong >= 1_000_000m) {
                    MessageBox.Show("Tổng số lượng nhập của mặt hàng này quá lớn.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    numSoLuong.Focus();
                    return;
                }
                existing.SoLuong += soLuong;
            } else {
                _items.Add(new ChiTietPhieuNhapDto {
                    MaNguyenLieu = nl.MaNguyenLieu,
                    TenNguyenLieu = nl.TenNguyenLieu,
                    DonViTinh = nl.DonViTinh,
                    SoLuong = soLuong,
                    DonGiaNhap = donGia
                });
            }

            UpdateGrid();
            numSoLuong.Value = 1;
            cboMonAn.Focus();
        }

        private void btnXoaChiTiet_Click(object sender, EventArgs e) {
            if (dgvChiTiet.SelectedRows.Count > 0) {
                var selected = dgvChiTiet.SelectedRows[0].DataBoundItem as ChiTietPhieuNhapDto;
                if (selected != null) {
                    _items.Remove(selected);
                    UpdateGrid();
                }
            } else {
                MessageBox.Show("Vui lòng chọn một mặt hàng trong danh sách bên dưới để bỏ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateGrid() {
            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = _items.ToList();

            decimal tongTien = _items.Sum(x => x.ThanhTien);
            lblTongTien.Text = $"TỔNG TIỀN PHIẾU NHẬP: {tongTien:N0} VNĐ";
        }

        private async void btnLuuPhieu_Click(object sender, EventArgs e) {
            if (cboNhaCungCap.SelectedValue == null) {
                MessageBox.Show("Vui lòng chọn nhà cung cấp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNhaCungCap.Focus();
                return;
            }

            if (_items.Count == 0) {
                MessageBox.Show("Phiếu nhập phải có ít nhất một nguyên vật liệu. Vui lòng thêm mặt hàng vào phiếu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string staffId = UserSession.CurrentUserId ?? UserSession.CurrentUsername;

            var dto = new PhieuNhapCreateDto {
                MaNhaCungCap = cboNhaCungCap.SelectedValue.ToString(),
                MaNhanVien = staffId,
                GhiChu = txtGhiChu.Text.Trim(),
                ChiTiet = _items.Select(x => new ChiTietPhieuNhapCreateDto {
                    MaNguyenLieu = x.MaNguyenLieu,
                    SoLuong = x.SoLuong,
                    DonGiaNhap = (double)x.DonGiaNhap
                }).ToList()
            };

            btnLuuPhieu.Enabled = false;
            btnLuuPhieu.Text = "Đang lưu & nhập kho...";

            try {
                var result = await _pnService.CreateAsync(dto);
                if (result.Success) {
                    MessageBox.Show(result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                } else {
                    MessageBox.Show(result.Message, "Lỗi lập phiếu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } finally {
                btnLuuPhieu.Enabled = true;
                btnLuuPhieu.Text = "Hoàn Tất & Nhập Kho";
            }
        }

        private void btnHuy_Click(object sender, EventArgs e) {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
