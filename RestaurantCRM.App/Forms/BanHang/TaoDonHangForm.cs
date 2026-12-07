using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantCRM.App.Controls.BanHang;
using RestaurantCRM.App.Forms.Common;
using RestaurantCRM.App.Forms.HoaDon;
using RestaurantCRM.App.Helpers;
using RestaurantCRM.App.Models;
using RestaurantCRM.App.Models.KhachHang;
using RestaurantCRM.App.Services;
using RestaurantCRM.App.Services.BanHang;

namespace RestaurantCRM.App.Forms.BanHang
{
    public class TaoDonHangForm : Form
    {
        // Services
        private readonly MonAnService _monAnService;
        private readonly LoaiMonService _loaiMonService;
        private readonly HoaDonService _hoaDonService;
        private readonly KhuyenMaiService _khuyenMaiService;
        private readonly OrderCalculationService _calcService;
        private readonly CartService _cartService;

        // UI Panel Builders
        private readonly CartPanelBuilder _cartBuilder;
        private readonly MenuPanelBuilder _menuBuilder;

        // Data caches
        private List<MonAnDto> _allMonAn = new List<MonAnDto>();
        private List<LoaiMonDto> _allLoaiMon = new List<LoaiMonDto>();
        private List<VoucherDto> _allVouchers = new List<VoucherDto>();

        private VoucherDto _appliedVoucher;
        private bool _autoApplyBestDeal = true;

        // Giá giỏ hàng lấy từ server (api/HoaDon/TinhTienGioHang): gom các thay đổi liên tiếp rồi mới gọi
        private readonly Timer _previewTimer = new Timer { Interval = 250 };
        private int _previewSeq;                         // tăng mỗi lần giỏ đổi: bỏ kết quả của lượt gọi cũ
        private CartPricing _pricing = CartPricing.Empty;

        private readonly Timer _autoRefreshTimer;
        private bool _isRefreshing = false;
        private readonly Label _lblNhanVien;

        // Tự điền tên khách theo SĐT
        private const string TenKhachMacDinh = "Khách mua mang đi";
        private const int SoChuSoSdtToiThieu = 10;
        private readonly KhachHangService _khachHangService = new KhachHangService();
        private readonly Timer _phoneLookupTimer = new Timer { Interval = 400 };
        private string _autoFilledName;   // tên do lần tự điền gần nhất đặt vào (null nếu chưa tự điền)

        public TaoDonHangForm()
        {
            _monAnService = new MonAnService();
            _loaiMonService = new LoaiMonService();
            _hoaDonService = new HoaDonService();
            _khuyenMaiService = new KhuyenMaiService();
            _calcService = new OrderCalculationService();
            _cartService = new CartService();

            Text = "Tạo đơn hàng mang đi tại quầy | Lẩu Phố";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1300, 800);
            MinimumSize = new Size(1080, 680);
            BackColor = ThemeManager.Bg;
            Font = new Font("Segoe UI", 9.5F);

            string staffName = UserSession.CurrentDisplayName ?? UserSession.CurrentUsername ?? "Nhân viên";
            _lblNhanVien = new Label
            {
                Text = $"Thu ngân: {staffName}",
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = ThemeManager.Muted,
                AutoSize = true
            };

            _cartBuilder = new CartPanelBuilder(Font);
            _menuBuilder = new MenuPanelBuilder(Font);

            WireEvents();

            BuildMainLayout();

            _autoRefreshTimer = new Timer { Interval = 15000 };
            _autoRefreshTimer.Tick += async (s, e) => await RefreshStockContinuouslyAsync();

            this.Load += async (s, e) =>
            {
                await InitData();
                if (IsDisposed) return; // form đã đóng trong lúc chờ API: không bật timer
                _autoRefreshTimer.Start();
            };

            this.Activated += async (s, e) =>
            {
                if (_allMonAn.Count > 0)
                    await RefreshStockContinuouslyAsync();
            };

            this.VisibleChanged += async (s, e) =>
            {
                if (Visible && _allMonAn.Count > 0)
                    await RefreshStockContinuouslyAsync();
            };

            this.FormClosing += (s, e) =>
            {
                _autoRefreshTimer.Stop();
                _autoRefreshTimer.Dispose();
                _phoneLookupTimer.Stop();
                _phoneLookupTimer.Dispose();
                _previewTimer.Stop();
                _previewTimer.Dispose();
            };
        }

        // ─────────────── Tự điền tên khách theo số điện thoại ───────────────
        private void OnCustomerPhoneChanged(string phone)
        {
            // Chờ nhân viên ngừng gõ ~0.4s rồi mới tra để tránh gọi API mỗi phím
            _phoneLookupTimer.Stop();
            _phoneLookupTimer.Start();
        }

        private async Task LookupCustomerByPhoneAsync()
        {
            _phoneLookupTimer.Stop();
            string phone = _cartBuilder.CustomerPhone;

            int digits = phone.Count(char.IsDigit);
            if (digits < SoChuSoSdtToiThieu)
            {
                ClearAutoFilledName();
                return;
            }

            KhachHangTraCuuDto res;
            try
            {
                res = await _khachHangService.TraCuuTheoSdtAsync(phone);
            }
            catch
            {
                return; // Lỗi mạng / không có quyền: bỏ qua, không chặn bán hàng
            }

            // Form đã đóng hoặc SĐT đã đổi trong lúc chờ API: bỏ kết quả cũ
            if (IsDisposed || !string.Equals(_cartBuilder.CustomerPhone, phone, StringComparison.Ordinal))
                return;

            if (res != null && res.TimThay && !string.IsNullOrWhiteSpace(res.HoTen))
            {
                if (CanOverwriteCustomerName())
                {
                    string name = res.HoTen.Trim();
                    _cartBuilder.SetCustomerName(name);
                    _autoFilledName = name;
                }
            }
            else
            {
                ClearAutoFilledName();
            }
        }

        /// <summary>Chỉ ghi đè khi ô tên đang trống, là tên mặc định, hoặc là tên do lần tự điền trước đặt.</summary>
        private bool CanOverwriteCustomerName()
        {
            string current = _cartBuilder.CustomerName;
            return string.IsNullOrWhiteSpace(current)
                   || string.Equals(current, TenKhachMacDinh, StringComparison.Ordinal)
                   || (_autoFilledName != null && string.Equals(current, _autoFilledName, StringComparison.Ordinal));
        }

        /// <summary>Không còn khớp khách: trả ô tên về mặc định nếu tên hiện tại là do tự điền.</summary>
        private void ClearAutoFilledName()
        {
            if (_autoFilledName != null && string.Equals(_cartBuilder.CustomerName, _autoFilledName, StringComparison.Ordinal))
                _cartBuilder.SetCustomerName(TenKhachMacDinh);
            _autoFilledName = null;
        }

        /// <summary>Mở popup nút "..." tra cứu khách hàng đang hoạt động và tự điền tên + SĐT.</summary>
        private async Task SelectCustomerAsync()
        {
            List<KhachHangTraCuuItemDto> list;
            Cursor = Cursors.WaitCursor;
            try
            {
                list = await _khachHangService.TraCuuNhanhAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Không tải được danh sách khách hàng: " + ex.Message, "Lỗi kết nối",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally
            {
                if (!IsDisposed) Cursor = Cursors.Default;
            }

            if (IsDisposed) return;

            string currentPhone = _cartBuilder.CustomerPhone;
            var columns = new[]
            {
                new LookupColumn<KhachHangTraCuuItemDto>("Mã KH", x => x.MaKhachHang, 85, bold: true, minWidth: 80),
                new LookupColumn<KhachHangTraCuuItemDto>("Họ tên", x => x.HoTen, 180, minWidth: 140),
                new LookupColumn<KhachHangTraCuuItemDto>("Số điện thoại", x => x.SoDienThoai, 120, minWidth: 105),
                new LookupColumn<KhachHangTraCuuItemDto>("Số đơn", x => x.SoDonHang.ToString("N0"), 70, DataGridViewContentAlignment.MiddleRight, minWidth: 65),
                new LookupColumn<KhachHangTraCuuItemDto>("Tổng chi tiêu", x => x.TongChiTieu.ToString("N0") + " đ", 115, DataGridViewContentAlignment.MiddleRight, bold: true, foreColor: ThemeManager.Primary, minWidth: 105)
            };

            using (var dlg = new LookupDialog<KhachHangTraCuuItemDto>(
                "Chọn khách hàng",
                "Tìm theo mã, họ tên hoặc số điện thoại để tự động điền thông tin đơn hàng.",
                "Gõ tên, số điện thoại hoặc mã khách hàng...",
                list,
                columns,
                x => new[] { x.MaKhachHang, x.HoTen, x.SoDienThoai },
                x => !string.IsNullOrWhiteSpace(currentPhone) && string.Equals(x.SoDienThoai, currentPhone, StringComparison.OrdinalIgnoreCase)))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedItem != null)
                {
                    _phoneLookupTimer.Stop();
                    string pickedName = string.IsNullOrWhiteSpace(dlg.SelectedItem.HoTen)
                        ? TenKhachMacDinh
                        : dlg.SelectedItem.HoTen.Trim();
                    string pickedPhone = dlg.SelectedItem.SoDienThoai?.Trim() ?? "";
                    _cartBuilder.SetCustomerInfo(pickedName, pickedPhone);
                    _autoFilledName = pickedName;
                }
            }
        }

        private void WireEvents()
        {
            // Sự kiện từ Cột Thực đơn
            _menuBuilder.DishSelected += OnDishSelected;
            _menuBuilder.FilterChanged += OnFilterChanged;

            // Sự kiện từ Cột Giỏ hàng
            _cartBuilder.QuantityChanged += OnCartQuantityChanged;
            _cartBuilder.ItemRemoved += OnCartItemRemoved;
            _cartBuilder.ClearCartRequested += OnClearCartRequested;
            _cartBuilder.QuickVoucherApplied += OnQuickVoucherApplied;
            _cartBuilder.SelectVoucherClicked += OnSelectVoucherClicked;
            _cartBuilder.PromoActionClicked += OnPromoActionClicked;
            _cartBuilder.CheckoutClicked += async () => await CheckoutAsync();
            _cartBuilder.CustomerPhoneChanged += OnCustomerPhoneChanged;
            _cartBuilder.SelectCustomerClicked += async () => await SelectCustomerAsync();
            _phoneLookupTimer.Tick += async (s, e) => await LookupCustomerByPhoneAsync();
            _cartBuilder.RetryPricingClicked += RequestPreview;
            _previewTimer.Tick += async (s, e) =>
            {
                _previewTimer.Stop();
                await RunPreviewAsync(autoVoucherRetry: true);
            };
        }

        private void BuildMainLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = ThemeManager.Bg,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            root.Controls.Add(_menuBuilder.BuildMenuColumn(_lblNhanVien), 0, 0);

            var cartWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(CartPanelBuilder.S(16), CartPanelBuilder.S(14), CartPanelBuilder.S(16), CartPanelBuilder.S(14))
            };
            cartWrapper.Controls.Add(_cartBuilder.BuildCartColumn());
            root.Controls.Add(cartWrapper, 1, 0);

            Controls.Add(root);
        }

        private async Task InitData()
        {
            try
            {
                _allLoaiMon = await _loaiMonService.GetAllAsync() ?? new List<LoaiMonDto>();
                if (IsDisposed) return; // form đã đóng trong lúc chờ API
                _menuBuilder.PopulateCategories(_allLoaiMon);

                var list = await _monAnService.GetAllAsync() ?? new List<MonAnDto>();
                if (IsDisposed) return;
                _allMonAn = list.Where(m => m.TrangThaiRaw != "Discontinued" && m.TrangThaiRaw != "Inactive").ToList();
                foreach (var m in _allMonAn)
                {
                    if (string.Equals(m.TrangThaiRaw, "OutOfStock", StringComparison.OrdinalIgnoreCase))
                        m.SoLuongTon = 0;
                }

                try
                {
                    _allVouchers = await _khuyenMaiService.GetVoucherListAsync() ?? new List<VoucherDto>();
                }
                catch { }
                if (IsDisposed) return;

                RefreshView();
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                MessageBox.Show(this, "Không thể tải dữ liệu thực đơn: " + ex.Message, "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshView()
        {
            _menuBuilder.RenderProducts(_allMonAn, _cartService, _calcService, _allVouchers);
            RequestPreview();
        }

        private void RenderCart()
        {
            _cartBuilder.Render(_cartService, _calcService, _appliedVoucher, _allVouchers, _pricing);
        }

        private string CurrentVoucherCode => _appliedVoucher?.MaVoucher ?? _appliedVoucher?.MaKmvoucher;

        /// <summary>Tiền hàng hiện tại theo server (dùng để gợi ý / lọc voucher). Chưa có giá server thì tạm theo giá gốc.</summary>
        private decimal CurrentSubTotal => _pricing.Status == CartPricingStatus.Ready && _cartService.DistinctCount > 0
            ? _pricing.SubTotal
            : _cartService.SubTotal;

        /// <summary>
        /// Các dòng gửi lên server. Không gửi mã KM món: server tự phân bổ quỹ suất (KM tốt nhất → KM kế tiếp → nguyên giá),
        /// nên lần tính tạm và lần tạo đơn cho cùng một kết quả.
        /// </summary>
        private List<CreateOrderItemDto> BuildOrderItems()
        {
            return _cartService.Items.Select(x => new CreateOrderItemDto
            {
                MaMon = x.MaMon,
                SoLuong = x.Quantity
            }).ToList();
        }

        /// <summary>Giỏ / voucher / khuyến mãi vừa đổi: đánh dấu đang tính và hẹn gọi server tính lại giá.</summary>
        private void RequestPreview()
        {
            _previewSeq++;
            _previewTimer.Stop();

            if (_cartService.DistinctCount == 0)
            {
                _pricing = CartPricing.Empty;
                if (_autoApplyBestDeal) _appliedVoucher = null;
                RenderCart();
                return;
            }

            _pricing = new CartPricing { Status = CartPricingStatus.Pending };
            RenderCart();
            _previewTimer.Start();
        }

        /// <summary>
        /// Gọi server tính giá giỏ hàng và hiển thị đúng kết quả đó. Ở chế độ tự chọn voucher, nếu voucher tốt nhất
        /// (theo tiền hàng server vừa trả) khác mã vừa gửi thì tính lại thêm 1 lượt với mã mới.
        /// </summary>
        private async Task RunPreviewAsync(bool autoVoucherRetry)
        {
            if (IsDisposed || _cartService.DistinctCount == 0) return;

            int seq = _previewSeq;
            string voucherCode = CurrentVoucherCode;
            var (preview, error) = await _hoaDonService.TinhTienGioHangAsync(BuildOrderItems(), voucherCode);

            // Giỏ đã đổi tiếp hoặc form đã đóng trong lúc chờ: bỏ kết quả cũ
            if (IsDisposed || seq != _previewSeq) return;

            if (preview == null)
            {
                _pricing = new CartPricing { Status = CartPricingStatus.Error, Error = error };
                RenderCart();
                return;
            }

            _cartService.ApplyServerPreview(preview);

            if (_autoApplyBestDeal && autoVoucherRetry)
            {
                var (best, _) = _calcService.FindBestVoucher((decimal)preview.TongTienHang, _allVouchers, _cartService.Items);
                string bestCode = best?.MaVoucher ?? best?.MaKmvoucher;
                if (!string.Equals(bestCode, voucherCode, StringComparison.OrdinalIgnoreCase))
                {
                    _appliedVoucher = best;
                    await RunPreviewAsync(autoVoucherRetry: false);
                    return;
                }
            }

            if (!preview.VoucherHopLe)
            {
                // Server không nhận voucher (chưa đủ điều kiện, hết suất...): bỏ mã, tổng server trả đã không trừ voucher
                _appliedVoucher = null;
            }

            if (_cartService.Items.Any(x => x.PricePending))
            {
                _pricing = new CartPricing
                {
                    Status = CartPricingStatus.Error,
                    Error = "Một số món không tính được giá (có thể vừa hết hàng hoặc ngừng bán)."
                };
                RenderCart();
                return;
            }

            _pricing = new CartPricing
            {
                Status = CartPricingStatus.Ready,
                SubTotal = (decimal)preview.TongTienHang,
                VoucherDiscount = preview.VoucherHopLe ? (decimal)preview.TienGiamVoucher : 0m,
                FinalTotal = (decimal)preview.TongThanhToan,
                VoucherError = preview.ThongBaoVoucher
            };
            RenderCart();
        }

        private void OnDishSelected(MonAnDto mon)
        {
            var (success, msg, isWarning) = _cartService.AddItem(mon, _allMonAn);
            if (!success)
            {
                MessageBox.Show(this, msg, isWarning ? "Thông báo tồn kho" : "Lỗi", MessageBoxButtons.OK, isWarning ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
                return;
            }

            RequestPreview();
            _menuBuilder.UpdateProductsInPlace(_allMonAn, _cartService, _calcService, _allVouchers);
        }

        private void OnFilterChanged()
        {
            _menuBuilder.UpdateProductsInPlace(_allMonAn, _cartService, _calcService, _allVouchers);
        }

        private void OnCartQuantityChanged(RestaurantCRM.App.Models.CartItem item, int newQty)
        {
            if (newQty <= 0)
            {
                var confirm = MessageBox.Show(this,
                    $"Bạn đã nhập số lượng là 0.\nXác nhận xóa món '{item.Name}' khỏi giỏ hàng?",
                    "Xác nhận xóa món", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    _cartService.RemoveItem(item);
                }
            }
            else
            {
                int delta = newQty - item.Quantity;
                var (success, msg) = _cartService.UpdateQuantity(item, delta, _allMonAn);
                if (!success)
                {
                    MessageBox.Show(this, msg, "Vượt quá tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            RequestPreview();
            _menuBuilder.UpdateProductsInPlace(_allMonAn, _cartService, _calcService, _allVouchers);
        }

        private void OnCartItemRemoved(RestaurantCRM.App.Models.CartItem item)
        {
            var confirm = MessageBox.Show(this,
                $"Xác nhận xóa món '{item.Name}' khỏi giỏ hàng?",
                "Xác nhận xóa món", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _cartService.RemoveItem(item);
                RequestPreview();
                _menuBuilder.UpdateProductsInPlace(_allMonAn, _cartService, _calcService, _allVouchers);
            }
        }

        private void OnClearCartRequested()
        {
            if (_cartService.DistinctCount == 0) return;

            var confirm = MessageBox.Show(this,
                $"Xóa toàn bộ {_cartService.DistinctCount} món đã chọn khỏi giỏ hàng?",
                "Xác nhận xóa giỏ hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (confirm == DialogResult.Yes)
            {
                _cartService.Clear();
                _appliedVoucher = null;
                RequestPreview();
                _menuBuilder.UpdateProductsInPlace(_allMonAn, _cartService, _calcService, _allVouchers);
            }
        }

        private async void OnQuickVoucherApplied(string code)
        {
            string trimmed = (code ?? "").Trim();
            if (string.IsNullOrWhiteSpace(trimmed) || trimmed == "Mã voucher...")
            {
                MessageBox.Show(this, "Vui lòng nhập mã voucher cần áp dụng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await RefreshStockContinuouslyAsync();

            var found = _allVouchers.FirstOrDefault(v => string.Equals(v.MaVoucher, trimmed, StringComparison.OrdinalIgnoreCase)
                                                      || string.Equals(v.MaKmvoucher, trimmed, StringComparison.OrdinalIgnoreCase));
            if (found == null)
            {
                MessageBox.Show(this, $"Mã voucher '{trimmed}' không tồn tại hoặc đã hết hiệu lực trên hệ thống.", "Mã không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (found.TrangThai != "Đang áp dụng")
            {
                MessageBox.Show(this, $"Voucher '{trimmed}' hiện có trạng thái: {found.TrangThai}.", "Không thể áp dụng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu là voucher món hoặc loại món: thông báo hệ thống đã tự động chọn mức giảm cao nhất áp thẳng vào món
            if (found.PhamViApDung == "THEO_MON" || found.PhamViApDung == "THEO_LOAI")
            {
                MessageBox.Show(this,
                    $"Mã [{found.MaVoucher}] là ưu đãi theo {(found.PhamViApDung == "THEO_LOAI" ? "loại món" : "món ăn")}.\n" +
                    "Các ưu đãi theo món và loại món được hệ thống tự động so sánh và áp dụng mức giảm cao nhất trực tiếp vào đơn giá món ăn. Khung này chỉ dùng cho voucher giảm theo toàn đơn hàng.",
                    "Ưu đãi tự động theo món", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            decimal subTotal = CurrentSubTotal;
            var (isEligible, _, missing) = _calcService.EvaluateVoucher(found, subTotal, _cartService.Items);
            if (!isEligible)
            {
                decimal minOrder = (decimal)(found.GiaTriDonToiThieu ?? 0);
                MessageBox.Show(this,
                    $"Đơn hàng chưa đạt điều kiện tối thiểu của voucher [{found.MaVoucher}].\n" +
                    $"• Yêu cầu tối thiểu: {minOrder:N0} đ\n" +
                    $"• Tiền món hiện tại: {subTotal:N0} đ\n" +
                    $"• Cần mua thêm: {missing:N0} đ",
                    "Chưa đủ điều kiện áp dụng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _appliedVoucher = found;
            _autoApplyBestDeal = false;
            _cartBuilder.ResetQuickVoucherText();

            // Báo số tiền giảm theo server (không dùng số App tự ước tính)
            int seq = await RefreshPricingNowAsync();
            if (IsDisposed || seq != _previewSeq) return;
            if (_pricing.Status != CartPricingStatus.Ready) return; // lỗi đã hiện ở ô tổng tiền

            if (_appliedVoucher == null)
            {
                MessageBox.Show(this,
                    string.IsNullOrWhiteSpace(_pricing.VoucherError) ? $"Voucher [{found.MaVoucher}] không áp dụng được cho đơn này." : _pricing.VoucherError,
                    "Không thể áp dụng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show(this, $"Áp dụng thành công voucher [{found.MaVoucher}]!\nTiết kiệm: {_pricing.VoucherDiscount:N0} đ.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>Tính lại giá ngay (không chờ gom thay đổi). Trả về lượt tính để nơi gọi kiểm tra kết quả còn mới.</summary>
        private async Task<int> RefreshPricingNowAsync()
        {
            RequestPreview();
            _previewTimer.Stop();
            int seq = _previewSeq;
            await RunPreviewAsync(autoVoucherRetry: true);
            return seq;
        }

        private async void OnSelectVoucherClicked()
        {
            await RefreshStockContinuouslyAsync();

            decimal subTotal = CurrentSubTotal;
            using (var dlg = new ChonVoucherDialog(subTotal, _allVouchers, _appliedVoucher, _cartService.Items))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _appliedVoucher = dlg.SelectedVoucher;
                    _autoApplyBestDeal = false;
                    RequestPreview();
                    _menuBuilder.UpdateProductsInPlace(_allMonAn, _cartService, _calcService, _allVouchers);
                }
            }
        }

        private void OnPromoActionClicked()
        {
            if (_appliedVoucher != null)
            {
                _appliedVoucher = null;
                _autoApplyBestDeal = false;
                RequestPreview();
            }
        }

        private async Task RefreshStockContinuouslyAsync()
        {
            if (_isRefreshing || IsDisposed) return;

            _isRefreshing = true;
            try
            {
                var list = await _monAnService.GetAllAsync();
                if (list == null || !list.Any() || IsDisposed) return;

                var available = list.Where(m => m.TrangThaiRaw != "Discontinued" && m.TrangThaiRaw != "Inactive").ToList();
                foreach (var m in available)
                {
                    if (string.Equals(m.TrangThaiRaw, "OutOfStock", StringComparison.OrdinalIgnoreCase))
                        m.SoLuongTon = 0;
                }
                bool stockChanged = HasMonAnStockChanged(_allMonAn, available);

                List<VoucherDto> latestVouchers = _allVouchers;
                try
                {
                    latestVouchers = await _khuyenMaiService.GetVoucherListAsync() ?? _allVouchers;
                }
                catch { }

                bool promosChanged = HasPromotionsChanged(_allVouchers, latestVouchers);
                if (!stockChanged && !promosChanged) return;

                _allMonAn = available;
                _allVouchers = latestVouchers;

                var (cartAltered, warningMsg) = _cartService.SyncStock(_allMonAn);

                // Cập nhật lại tham chiếu _appliedVoucher từ danh sách mới nếu có
                if (_appliedVoucher != null)
                {
                    _appliedVoucher = _allVouchers.FirstOrDefault(v =>
                        string.Equals(v.MaKmvoucher, _appliedVoucher.MaKmvoucher, StringComparison.OrdinalIgnoreCase) &&
                        v.TrangThai == "Đang áp dụng");
                }

                _menuBuilder.UpdateProductsInPlace(_allMonAn, _cartService, _calcService, _allVouchers);

                // Giá món, tồn kho hoặc khuyến mãi đổi: tính lại giá giỏ trên server (quỹ suất có thể đã bị đơn khác dùng)
                if (cartAltered || promosChanged || (stockChanged && _cartService.DistinctCount > 0))
                {
                    RequestPreview();
                    if (!string.IsNullOrEmpty(warningMsg))
                    {
                        MessageBox.Show(this, "Thông báo đồng bộ tồn kho trong lúc bán:" + warningMsg, "Cập nhật tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch { }
            finally
            {
                _isRefreshing = false;
            }
        }

        private static bool HasPromotionsChanged(List<VoucherDto> oldVouchers, List<VoucherDto> newVouchers)
        {
            if (oldVouchers == null || newVouchers == null) return true;
            if (oldVouchers.Count != newVouchers.Count) return true;

            for (int i = 0; i < oldVouchers.Count; i++)
            {
                var a = oldVouchers[i];
                var b = newVouchers[i];
                if (a.MaKmvoucher != b.MaKmvoucher ||
                    a.MaVoucher != b.MaVoucher ||
                    a.MaChuongTrinh != b.MaChuongTrinh ||
                    a.TrangThai != b.TrangThai ||
                    a.PhanTramGiam != b.PhanTramGiam ||
                    a.TienGiam != b.TienGiam ||
                    a.GiaTriDonToiThieu != b.GiaTriDonToiThieu ||
                    a.GiamToiDa != b.GiamToiDa ||
                    a.SoLuongDaDung != b.SoLuongDaDung ||
                    a.SoLuongToiDa != b.SoLuongToiDa ||
                    a.PhamViApDung != b.PhamViApDung ||
                    a.MaMon != b.MaMon ||
                    a.MaLoaiMon != b.MaLoaiMon ||
                    a.HinhThuc != b.HinhThuc)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasMonAnStockChanged(List<MonAnDto> oldList, List<MonAnDto> newList)
        {
            if (oldList == null || newList == null) return true;
            if (oldList.Count != newList.Count) return true;
            for (int i = 0; i < oldList.Count; i++)
            {
                var a = oldList[i];
                var b = newList[i];
                if (a.MaMonAn != b.MaMonAn ||
                    a.SoLuongTon != b.SoLuongTon ||
                    a.Gia != b.Gia ||
                    a.TrangThaiRaw != b.TrangThaiRaw ||
                    a.TenMonAn != b.TenMonAn)
                {
                    return true;
                }

                int aBom = a.DinhLuong?.Count ?? 0;
                int bBom = b.DinhLuong?.Count ?? 0;
                if (aBom != bBom) return true;
                for (int j = 0; j < aBom; j++)
                {
                    var da = a.DinhLuong[j];
                    var db = b.DinhLuong[j];
                    if (da.MaNguyenLieu != db.MaNguyenLieu ||
                        da.SoLuongCan != db.SoLuongCan ||
                        da.SoLuongTon != db.SoLuongTon ||
                        da.TrangThai != db.TrangThai)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private async Task CheckoutAsync()
        {
            if (_cartService.DistinctCount == 0)
            {
                MessageBox.Show(this, "Vui lòng chọn ít nhất một món ăn vào giỏ hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (var item in _cartService.Items)
            {
                if (item.Quantity > item.MaxStock)
                {
                    MessageBox.Show(this,
                        $"Món '{item.Name}' đang đặt {item.Quantity} suất nhưng trong kho chỉ còn {item.MaxStock} suất.\nVui lòng điều chỉnh lại số lượng trước khi xác nhận.",
                        "Vượt quá số lượng còn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Kiểm tra tổng nguyên liệu dùng chung và tính khả dụng trên Server trước khi mở hộp thoại xác nhận
            var checkItems = _cartService.Items.Select(x => new CreateOrderItemDto
            {
                MaMon = x.MaMon,
                SoLuong = x.Quantity
            }).ToList();

            _cartBuilder.SetPayButtonEnabled(false);
            try
            {
                var (isValidCart, cartError) = await _hoaDonService.KiemTraGioHangAsync(checkItems);
                if (!isValidCart)
                {
                    MessageBox.Show(this, cartError, "Không đủ tồn kho / Món không khả dụng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    await RefreshStockContinuouslyAsync();
                    return;
                }
            }
            finally
            {
                _cartBuilder.SetPayButtonEnabled(true);
            }

            string staffId = UserSession.CurrentUserId ?? UserSession.CurrentUsername;
            string staffName = UserSession.CurrentDisplayName ?? UserSession.CurrentUsername ?? "Nhân viên";

            // Các dòng gửi lên server: dùng chung cho bước tính tiền và bước tạo đơn để 2 bên tính trên cùng dữ liệu
            string voucherCode = CurrentVoucherCode;
            var orderItems = BuildOrderItems();

            // Số tiền báo khách lấy từ server (không dùng số App tự tính), để thu đúng bằng số được ghi vào hóa đơn
            CartPreviewResponseDto preview;
            _cartBuilder.SetPayButtonEnabled(false);
            try
            {
                string previewError;
                (preview, previewError) = await _hoaDonService.TinhTienGioHangAsync(orderItems, voucherCode);
                if (preview == null)
                {
                    MessageBox.Show(this, previewError, "Không thể tính tiền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            finally
            {
                _cartBuilder.SetPayButtonEnabled(true);
            }

            if (!preview.VoucherHopLe)
            {
                MessageBox.Show(this,
                    $"{preview.ThongBaoVoucher}\n\nVui lòng bỏ hoặc chọn lại voucher rồi xác nhận lại.",
                    "Voucher không còn áp dụng được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subTotal = (decimal)preview.TongTienHang;
            decimal voucherDiscount = (decimal)preview.TienGiamVoucher;
            decimal finalTotal = (decimal)preview.TongThanhToan;

            // Cập nhật giỏ theo đúng lần tính mới nhất này (quỹ suất có thể vừa đổi), bỏ kết quả các lượt tính đang chờ
            _previewSeq++;
            _previewTimer.Stop();
            _cartService.ApplyServerPreview(preview);
            if (_cartService.Items.Any(x => x.PricePending))
            {
                _pricing = new CartPricing { Status = CartPricingStatus.Error, Error = "Một số món không tính được giá." };
                RenderCart();
                MessageBox.Show(this, "Một số món không tính được giá (có thể vừa hết hàng hoặc ngừng bán). Vui lòng kiểm tra lại giỏ hàng.",
                    "Không thể tính tiền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _pricing = new CartPricing
            {
                Status = CartPricingStatus.Ready,
                SubTotal = subTotal,
                VoucherDiscount = voucherDiscount,
                FinalTotal = finalTotal
            };
            RenderCart();

            string tenKhach = string.IsNullOrWhiteSpace(_cartBuilder.CustomerName) ? "Khách mua mang đi" : _cartBuilder.CustomerName;
            string sdt = _cartBuilder.CustomerPhone;
            string ghiChu = string.IsNullOrWhiteSpace(_cartBuilder.Note) ? "Bán mang đi tại quầy" : _cartBuilder.Note;
            string paymentMethod = _cartBuilder.PaymentMethod;

            // Ảnh chụp giỏ theo các phân đoạn giá server vừa trả (giỏ có thể bị đồng bộ nền trong lúc hộp thoại mở)
            var cartSnapshot = _cartService.Items.Select(x => new CartItem
            {
                MaMon = x.MaMon,
                Name = x.Name,
                BasePrice = x.BasePrice,
                Quantity = x.Quantity,
                MaxStock = x.MaxStock,
                Segments = x.Segments.Select(s => new CartPriceSegment
                {
                    Quantity = s.Quantity,
                    UnitPrice = s.UnitPrice,
                    UnitDiscount = s.UnitDiscount,
                    PromoCode = s.PromoCode
                }).ToList()
            }).ToList();

            using (var previewDlg = new XacNhanDonHangDialog(
                tenKhach: tenKhach,
                sdt: sdt,
                ghiChu: ghiChu,
                staffName: staffName,
                items: cartSnapshot,
                subTotal: subTotal,
                appliedVoucher: _appliedVoucher,
                voucherDiscount: voucherDiscount,
                finalTotal: finalTotal,
                phuongThuc: paymentMethod))
            {
                if (previewDlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
            }

            var req = new CreateOrderRequestDto
            {
                TenKhachHang = tenKhach,
                SoDienThoai = sdt,
                DiaChiGiao = ghiChu,
                PhuongThucThanhToan = paymentMethod,
                MaNhanVien = staffId,
                MaKmvoucher = voucherCode,
                TongThanhToanDuKien = preview.TongThanhToan,
                Items = orderItems
            };

            _cartBuilder.SetPayButtonEnabled(false);
            try
            {
                var (success, message, orderRes) = await _hoaDonService.CreateOrderAsync(req);
                if (success)
                {
                    string maHoaDon = orderRes?.MaHoaDon;
                    decimal actualSubTotal = orderRes?.TongTienHang.HasValue == true ? (decimal)orderRes.TongTienHang.Value : subTotal;
                    decimal actualVoucherDiscount = orderRes?.TienGiamVoucher.HasValue == true ? (decimal)orderRes.TienGiamVoucher.Value : voucherDiscount;
                    decimal actualFinalTotal = orderRes?.TongThanhToan.HasValue == true ? (decimal)orderRes.TongThanhToan.Value : finalTotal;

                    string voucherMsg = _appliedVoucher != null && actualVoucherDiscount > 0
                        ? $"Ưu đãi voucher ({_appliedVoucher.MaVoucher}): -{actualVoucherDiscount:N0} đ\n"
                        : "";
                    var confirm = MessageBox.Show(this,
                        $"Tạo hóa đơn mang đi thành công!\n\n" +
                        $"Mã hóa đơn: #{maHoaDon}\n" +
                        $"Nhân viên lập đơn: {staffName}\n" +
                        $"Phương thức thanh toán: {paymentMethod}\n" +
                        $"Tiền món: {actualSubTotal:N0} đ\n" +
                        voucherMsg +
                        $"Tổng thanh toán: {actualFinalTotal:N0} đ\n\n" +
                        $"Bạn có muốn mở xem chi tiết hóa đơn vừa tạo không?",
                        "Tạo đơn thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    _cartService.Clear();
                    _appliedVoucher = null;
                    _autoApplyBestDeal = true;
                    RequestPreview();

                    await InitData();

                    if (confirm == DialogResult.Yes && !string.IsNullOrEmpty(maHoaDon))
                    {
                        using (var dialog = new HoaDonDialog(maHoaDon))
                        {
                            dialog.ShowDialog(this);
                        }
                    }
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show(this, message, "Lỗi tạo hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _cartBuilder.SetPayButtonEnabled(true);
            }
        }
    }
}
