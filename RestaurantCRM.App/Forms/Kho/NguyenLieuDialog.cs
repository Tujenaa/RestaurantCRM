using RestaurantCRM.Shared;
using System;
using System.Drawing;
using System.Windows.Forms;
using RestaurantCRM.AdminApp.Helpers;
using RestaurantCRM.AdminApp.Models;
using RestaurantCRM.AdminApp.Services;

namespace RestaurantCRM.AdminApp.Forms.Kho {
    public partial class NguyenLieuDialog : Form {
        private readonly NguyenLieuService _service;
        private readonly NguyenLieuDto _editingItem;
        private readonly bool _isEditMode;

        public NguyenLieuDto CreatedOrUpdatedNguyenLieu { get; private set; }

        // Tồn tối thiểu: tạo bằng code (không sửa Designer), chèn ngay dưới ô tồn kho
        private readonly Label _lblTonToiThieu = new Label { Text = "Tồn tối thiểu:", AutoSize = true };
        private readonly NumericUpDown _numTonToiThieu = new NumericUpDown {
            DecimalPlaces = 2, Maximum = 1000000, Increment = 1, TextAlign = HorizontalAlignment.Right
        };

        public NguyenLieuDialog(NguyenLieuService service, string prefilledName = "") {
            InitializeComponent();
            ThemOTonToiThieu();
            _service = service;
            _isEditMode = false;
            if (!string.IsNullOrWhiteSpace(prefilledName)) {
                txtTenNL.Text = prefilledName.Trim();
            }
        }

        public NguyenLieuDialog(NguyenLieuService service, NguyenLieuDto item) {
            InitializeComponent();
            ThemOTonToiThieu();
            _service = service;
            _editingItem = item;
            _isEditMode = item != null;
        }

        private void ThemOTonToiThieu() {
            const int dong = 37;   // khoảng cách 1 hàng trong form
            _lblTonToiThieu.Font = lblTonKho.Font;
            _lblTonToiThieu.ForeColor = lblTonKho.ForeColor;
            _lblTonToiThieu.Location = new Point(lblTonKho.Left, lblTrangThai.Top);
            _numTonToiThieu.Font = numTonKho.Font;
            _numTonToiThieu.Location = new Point(numTonKho.Left, cboTrangThai.Top);
            _numTonToiThieu.Size = numTonKho.Size;
            new ToolTip().SetToolTip(_numTonToiThieu, "Còn hàng nhưng tồn <= mức này thì kho cảnh báo \"Sắp hết\". Để 0 nếu không cần cảnh báo.");

            foreach (Control c in new Control[] { lblTrangThai, cboTrangThai, btnLuu, btnHuy }) {
                c.Top += dong;
            }
            Controls.Add(_lblTonToiThieu);
            Controls.Add(_numTonToiThieu);
            cboDVT.TextChanged += (s, e) => CapNhatCheDoSoLuong();
            ClientSize = new Size(ClientSize.Width, ClientSize.Height + dong);
        }

        /// <summary>Số lượng theo đơn vị đang chọn: đơn vị đo lường (kg, lít...) 2 chữ số thập phân, đơn vị đếm số nguyên.</summary>
        private void CapNhatCheDoSoLuong() {
            string dvt = cboDVT.Text;
            numTonKho.DecimalPlaces = DonViTinhHelper.ChoPhepSoLe(dvt) ? 2 : 0;  // chỉ hiển thị, không sửa giá trị tồn
            DonViTinhUiHelper.CauHinhO(_numTonToiThieu, dvt);
        }

        private void NguyenLieuDialog_Load(object sender, EventArgs e) {
            if (_isEditMode && _editingItem != null) {
                lblTieuDe.Text = "Cập Nhật Nguyên Vật Liệu";
                this.Text = "Sửa Thông Tin Nguyên Vật Liệu";
                txtMaNL.Text = _editingItem.MaNguyenLieu ?? "";
                txtTenNL.Text = _editingItem.TenNguyenLieu ?? "";
                cboDVT.Text = _editingItem.DonViTinh ?? "";
                numGiaNhap.Value = Math.Min(numGiaNhap.Maximum, Math.Max(0, _editingItem.GiaNhapGanNhat));
                numTonKho.Value = Math.Min(numTonKho.Maximum, Math.Max(0, _editingItem.SoLuongTon));
                numTonKho.Enabled = false; // Tồn kho chỉ đổi qua sổ kho: phiếu nhập, bán hàng, kiểm kê
                lblTonKho.Text = "Tồn kho hiện tại:";
                _numTonToiThieu.Value = Math.Min(_numTonToiThieu.Maximum, Math.Max(0, _editingItem.TonToiThieu ?? 0));

                if (string.Equals(_editingItem.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase)) {
                    cboTrangThai.SelectedIndex = 1;
                } else {
                    cboTrangThai.SelectedIndex = 0;
                }
            } else {
                lblTieuDe.Text = "Thêm Nguyên Vật Liệu Mới";
                this.Text = "Thêm Nguyên Liệu Mới";
                txtMaNL.Text = "(Tự động sinh: NLxx)";
                // Nguyên liệu mới luôn có tồn 0: hàng chỉ vào kho qua phiếu nhập
                lblTonKho.Text = "Tồn kho:";
                numTonKho.Value = 0;
                numTonKho.Enabled = false;
                new ToolTip().SetToolTip(numTonKho, "Nguyên liệu mới có tồn 0. Sau khi lưu, lập phiếu nhập để đưa hàng vào kho.");
                cboTrangThai.SelectedIndex = 0;
                if (cboDVT.Items.Count > 0 && string.IsNullOrEmpty(cboDVT.Text)) {
                    cboDVT.SelectedIndex = 0; // "kg"
                }
            }

            CapNhatCheDoSoLuong();
            txtTenNL.Focus();
        }

        private async void btnLuu_Click(object sender, EventArgs e) {
            string tenNL = txtTenNL.Text.Trim();
            string dvt = cboDVT.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenNL)) {
                MessageBox.Show("Vui lòng nhập tên nguyên vật liệu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNL.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(dvt)) {
                MessageBox.Show("Vui lòng chọn hoặc nhập đơn vị tính (ví dụ: kg, g, lít, quả, hộp...).", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDVT.Focus();
                return;
            }

            btnLuu.Enabled = false;
            btnLuu.Text = "Đang lưu...";

            try {
                string trangThai = (cboTrangThai.SelectedIndex == 1) ? "Inactive" : "Active";
                decimal giaNhap = numGiaNhap.Value;

                if (_isEditMode && _editingItem != null) {
                    var updateDto = new NguyenLieuDto {
                        MaNguyenLieu = _editingItem.MaNguyenLieu,
                        TenNguyenLieu = tenNL,
                        DonViTinh = dvt,
                        GiaNhapGanNhat = giaNhap,
                        SoLuongTon = _editingItem.SoLuongTon,   // API bỏ qua khi sửa
                        TonToiThieu = _numTonToiThieu.Value,
                        TrangThai = trangThai
                    };

                    var result = await _service.UpdateAsync(_editingItem.MaNguyenLieu, updateDto);
                    if (result.Success) {
                        CreatedOrUpdatedNguyenLieu = updateDto;
                        MessageBox.Show(result.Message, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    } else {
                        MessageBox.Show(result.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                } else {
                    var newDto = new NguyenLieuDto {
                        TenNguyenLieu = tenNL,
                        DonViTinh = dvt,
                        GiaNhapGanNhat = giaNhap,   // giá tham khảo, giá thật lấy từ phiếu nhập
                        SoLuongTon = 0,
                        TonToiThieu = _numTonToiThieu.Value,
                        TrangThai = trangThai
                    };

                    var result = await _service.CreateAsync(newDto);
                    if (result.Success) {
                        CreatedOrUpdatedNguyenLieu = result.CreatedItem ?? newDto;
                        MessageBox.Show($"Thêm nguyên vật liệu '{tenNL}' thành công!\n\nTồn kho hiện là 0. Lập phiếu nhập để đưa hàng vào kho.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        DialogResult = DialogResult.OK;
                        Close();
                    } else {
                        MessageBox.Show(result.Message, "Lỗi thêm mới", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            } catch (Exception ex) {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            } finally {
                btnLuu.Enabled = true;
                btnLuu.Text = "Lưu lại";
            }
        }

        private void btnHuy_Click(object sender, EventArgs e) {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
