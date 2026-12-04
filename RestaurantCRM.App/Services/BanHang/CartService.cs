using System;
using System.Collections.Generic;
using System.Linq;
using RestaurantCRM.AdminApp.Models;

namespace RestaurantCRM.AdminApp.Services.BanHang
{
    /// <summary>
    /// Chuyên trách quản lý dữ liệu giỏ hàng:
    /// - Thêm món, tăng giảm số lượng, xóa món
    /// - Kiểm tra giới hạn số lượng theo tồn kho thực tế
    /// - Đồng bộ tồn kho nền khi hệ thống có cập nhật mới
    /// </summary>
    public class CartService
    {
        private readonly List<CartItem> _cart = new List<CartItem>();

        public IReadOnlyList<CartItem> Items => _cart;
        public int DistinctCount => _cart.Count;
        public int TotalQuantity => _cart.Sum(x => x.Quantity);
        public decimal SubTotal => _cart.Sum(x => x.LineTotal);

        /// <summary>
        /// Tính số suất có thể thêm tiếp của một món sau khi đã trừ đi nguyên liệu bị chiếm bởi toàn bộ giỏ hàng hiện tại
        /// (hỗ trợ trừ suất chéo giữa các món dùng chung nguyên liệu).
        /// </summary>
        public int GetRemainingServings(MonAnDto mon, IEnumerable<MonAnDto> allMonAn)
        {
            if (mon == null || mon.SoLuongTon <= 0) return 0;

            int byDishStock = Math.Max(0, mon.SoLuongTon - GetQuantityInCart(mon.MaMonAn));
            if (byDishStock <= 0) return 0;

            if (mon.DinhLuong == null || mon.DinhLuong.Count == 0)
                return byDishStock;

            // Phòng trường hợp API cũ chưa trả về trường soLuongTon của nguyên liệu
            if (mon.DinhLuong.All(dl => dl.SoLuongTon <= 0m))
                return byDishStock;

            var usedByNl = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            if (allMonAn != null && _cart.Count > 0)
            {
                var dishMap = new Dictionary<string, MonAnDto>(StringComparer.OrdinalIgnoreCase);
                foreach (var d in allMonAn)
                {
                    if (d != null && !string.IsNullOrEmpty(d.MaMonAn))
                        dishMap[d.MaMonAn] = d;
                }

                foreach (var c in _cart)
                {
                    if (c.Quantity <= 0) continue;
                    if (!dishMap.TryGetValue(c.MaMon, out var d) || d.DinhLuong == null) continue;
                    foreach (var dl in d.DinhLuong)
                    {
                        if (string.IsNullOrEmpty(dl.MaNguyenLieu) || dl.SoLuongCan <= 0m) continue;
                        usedByNl[dl.MaNguyenLieu] = usedByNl.TryGetValue(dl.MaNguyenLieu, out var cur)
                            ? cur + dl.SoLuongCan * c.Quantity
                            : dl.SoLuongCan * c.Quantity;
                    }
                }
            }

            decimal minRemaining = decimal.MaxValue;
            foreach (var dl in mon.DinhLuong)
            {
                if (dl.SoLuongCan <= 0m) return 0;
                if (string.Equals(dl.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase)) return 0;

                decimal used = !string.IsNullOrEmpty(dl.MaNguyenLieu) && usedByNl.TryGetValue(dl.MaNguyenLieu, out var u) ? u : 0m;
                decimal remTon = dl.SoLuongTon - used;
                if (remTon <= 0m) return 0;

                decimal suat = Math.Floor(remTon / dl.SoLuongCan);
                if (suat < minRemaining) minRemaining = suat;
            }

            if (minRemaining == decimal.MaxValue || minRemaining <= 0m) return 0;
            int byIngredients = minRemaining > int.MaxValue ? int.MaxValue : (int)minRemaining;
            return Math.Min(byIngredients, byDishStock);
        }

        /// <summary>
        /// Thêm món vào giỏ hàng. Trả về thông báo lỗi nếu hết hàng hoặc vượt tồn kho (tính cả nguyên liệu dùng chung).
        /// </summary>
        public (bool success, string message, bool isWarning) AddItem(
            MonAnDto mon,
            IEnumerable<MonAnDto> allMonAn = null)
        {
            if (mon == null) return (false, "Món ăn không hợp lệ.", true);

            if (mon.SoLuongTon <= 0)
            {
                return (false, $"Món '{mon.TenMonAn}' hiện đã hết hàng trong kho.", true);
            }

            int remaining = GetRemainingServings(mon, allMonAn);
            var item = _cart.FirstOrDefault(x => x.MaMon == mon.MaMonAn);

            if (remaining <= 0)
            {
                if (item != null && item.Quantity >= mon.SoLuongTon)
                {
                    return (false, $"Món '{mon.TenMonAn}' trong kho chỉ còn {mon.SoLuongTon} suất.\nKhông thể đặt thêm vượt quá số lượng còn lại.", true);
                }
                return (false, $"Không đủ nguyên liệu dùng chung trong kho để thêm món '{mon.TenMonAn}' (các món trong giỏ đã sử dụng hết phần nguyên liệu còn lại).", true);
            }

            if (item == null)
            {
                _cart.Add(new CartItem
                {
                    MaMon = mon.MaMonAn,
                    Name = mon.TenMonAn,
                    BasePrice = mon.Gia,
                    Quantity = 1,
                    MaxStock = mon.SoLuongTon,
                    MaLoaiMon = mon.MaLoaiMon,
                    GiaVon = mon.GiaVonUocTinh
                });
                return (true, null, false);
            }

            item.Quantity++;
            item.MaxStock = mon.SoLuongTon;
            return (true, null, false);
        }

        /// <summary>
        /// Gán giá từng phần theo kết quả server (api/HoaDon/TinhTienGioHang) cho các món trong giỏ.
        /// Chỉ nhận kết quả khớp đúng số lượng hiện tại; món không khớp giữ trạng thái "đang tính".
        /// </summary>
        public void ApplyServerPreview(CartPreviewResponseDto preview)
        {
            var byMon = new Dictionary<string, CartPreviewItemDto>(StringComparer.OrdinalIgnoreCase);
            if (preview?.ChiTiet != null)
            {
                foreach (var ct in preview.ChiTiet)
                {
                    if (!string.IsNullOrEmpty(ct?.MaMon) && !byMon.ContainsKey(ct.MaMon))
                        byMon[ct.MaMon] = ct;
                }
            }

            foreach (var item in _cart)
            {
                item.Segments = new List<CartPriceSegment>();
                if (!byMon.TryGetValue(item.MaMon ?? "", out var sv) || sv.SoLuong != item.Quantity) continue;

                item.BasePrice = (decimal)sv.DonGiaGoc;
                if (sv.PhanDoan != null && sv.PhanDoan.Count > 0)
                {
                    foreach (var pd in sv.PhanDoan)
                    {
                        if (pd.SoLuong <= 0) continue;
                        item.Segments.Add(new CartPriceSegment
                        {
                            Quantity = pd.SoLuong,
                            UnitPrice = (decimal)pd.DonGiaSauGiam,
                            UnitDiscount = (decimal)pd.TienGiamDonVi,
                            PromoCode = pd.MaKhuyenMai
                        });
                    }
                }
                else
                {
                    // Server cũ chưa trả phân đoạn: dựng từ số liệu tổng (giảm / nguyên giá)
                    int giam = Math.Max(0, Math.Min(sv.SoLuongDuocGiam, sv.SoLuong));
                    if (giam > 0)
                        item.Segments.Add(new CartPriceSegment
                        {
                            Quantity = giam,
                            UnitPrice = (decimal)sv.DonGiaSauGiam,
                            UnitDiscount = (decimal)(sv.DonGiaGoc - sv.DonGiaSauGiam)
                        });
                    if (sv.SoLuong - giam > 0)
                        item.Segments.Add(new CartPriceSegment
                        {
                            Quantity = sv.SoLuong - giam,
                            UnitPrice = (decimal)sv.DonGiaGoc
                        });
                }
            }
        }

        /// <summary>
        /// Tăng hoặc giảm số lượng của một món trong giỏ (kiểm tra cả nguyên liệu dùng chung).
        /// </summary>
        public (bool success, string message) UpdateQuantity(CartItem item, int delta, IEnumerable<MonAnDto> allMonAn = null)
        {
            if (item == null) return (false, null);

            int targetQty = item.Quantity + delta;
            if (targetQty <= 0)
            {
                _cart.Remove(item);
                return (true, null);
            }

            if (delta > 0)
            {
                var mon = allMonAn?.FirstOrDefault(m => string.Equals(m.MaMonAn, item.MaMon, StringComparison.OrdinalIgnoreCase));
                if (mon != null)
                {
                    item.MaxStock = mon.SoLuongTon;
                    int canAdd = GetRemainingServings(mon, allMonAn);
                    if (delta > canAdd)
                    {
                        string msg = canAdd > 0
                            ? $"Món '{item.Name}' chỉ có thể thêm tối đa {canAdd} suất nữa (tổng {item.Quantity + canAdd} suất) theo nguyên liệu còn lại trong kho."
                            : $"Không đủ nguyên liệu trong kho để tăng thêm món '{item.Name}'.";
                        return (false, msg);
                    }
                }
                else if (targetQty > item.MaxStock)
                {
                    return (false, $"Món '{item.Name}' trong kho chỉ còn {item.MaxStock} suất.\nKhông thể tăng thêm.");
                }
            }

            item.Quantity = targetQty;
            return (true, null);
        }

        /// <summary>
        /// Xóa một món khỏi giỏ hàng.
        /// </summary>
        public void RemoveItem(CartItem item)
        {
            if (item != null)
            {
                _cart.Remove(item);
            }
        }

        /// <summary>
        /// Xóa sạch giỏ hàng.
        /// </summary>
        public void Clear()
        {
            _cart.Clear();
        }

        /// <summary>
        /// Lấy số lượng của món đang có trong giỏ hàng.
        /// </summary>
        public int GetQuantityInCart(string maMon)
        {
            var item = _cart.FirstOrDefault(x => x.MaMon == maMon);
            return item?.Quantity ?? 0;
        }

        /// <summary>
        /// Đồng bộ giỏ hàng với dữ liệu tồn kho mới nhất từ hệ thống (tính cả nguyên liệu dùng chung).
        /// Tự động gỡ món hết hàng hoặc hạ số lượng nếu vượt quá tồn kho.
        /// </summary>
        public (bool cartAltered, string warningMsg) SyncStock(IEnumerable<MonAnDto> latestMonAn)
        {
            if (latestMonAn == null) return (false, "");

            var monAnList = latestMonAn.ToList();
            bool cartAltered = false;
            string warningMsg = "";

            // Theo dõi tồn nguyên liệu còn lại khi duyệt lần lượt các món trong giỏ
            var remTonByNl = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (var m in monAnList)
            {
                if (m?.DinhLuong == null) continue;
                foreach (var dl in m.DinhLuong)
                {
                    if (!string.IsNullOrEmpty(dl.MaNguyenLieu) && dl.SoLuongTon > 0m && !remTonByNl.ContainsKey(dl.MaNguyenLieu))
                    {
                        remTonByNl[dl.MaNguyenLieu] = dl.SoLuongTon;
                    }
                }
            }

            var toRemove = new List<CartItem>();
            foreach (var item in _cart)
            {
                var found = monAnList.FirstOrDefault(m => m.MaMonAn == item.MaMon);
                int maxByDish = found != null ? found.SoLuongTon : 0;
                item.MaxStock = maxByDish;

                int allowed = maxByDish;
                bool hasBomStock = found?.DinhLuong != null && found.DinhLuong.Count > 0 && found.DinhLuong.Any(dl => dl.SoLuongTon > 0m);
                if (allowed > 0 && hasBomStock)
                {
                    decimal minByIng = decimal.MaxValue;
                    foreach (var dl in found.DinhLuong)
                    {
                        if (dl.SoLuongCan <= 0m || string.Equals(dl.TrangThai, "Inactive", StringComparison.OrdinalIgnoreCase))
                        {
                            minByIng = 0m;
                            break;
                        }
                        decimal rem = !string.IsNullOrEmpty(dl.MaNguyenLieu) && remTonByNl.TryGetValue(dl.MaNguyenLieu, out var r)
                            ? r
                            : dl.SoLuongTon;
                        decimal suat = rem <= 0m ? 0m : Math.Floor(rem / dl.SoLuongCan);
                        if (suat < minByIng) minByIng = suat;
                    }
                    int maxByIng = minByIng == decimal.MaxValue || minByIng <= 0m
                        ? 0
                        : (minByIng > int.MaxValue ? int.MaxValue : (int)minByIng);
                    allowed = Math.Min(allowed, maxByIng);
                }

                if (allowed <= 0)
                {
                    toRemove.Add(item);
                    cartAltered = true;
                    warningMsg += $"\n• Món '{item.Name}' vừa hết hàng/hết nguyên liệu trên hệ thống (đã gỡ khỏi giỏ).";
                }
                else
                {
                    if (item.Quantity > allowed)
                    {
                        item.Quantity = allowed;
                        cartAltered = true;
                        warningMsg += $"\n• Món '{item.Name}' chỉ còn đáp ứng tối đa {allowed} suất theo nguyên liệu hiện có (đã điều chỉnh số lượng).";
                    }

                    if (hasBomStock)
                    {
                        foreach (var dl in found.DinhLuong)
                        {
                            if (string.IsNullOrEmpty(dl.MaNguyenLieu) || dl.SoLuongCan <= 0m) continue;
                            if (remTonByNl.TryGetValue(dl.MaNguyenLieu, out var cur))
                                remTonByNl[dl.MaNguyenLieu] = Math.Max(0m, cur - dl.SoLuongCan * item.Quantity);
                        }
                    }
                }
            }

            foreach (var r in toRemove)
                _cart.Remove(r);

            return (cartAltered, warningMsg);
        }
    }
}
