using System;
using System.Collections.Generic;
using System.Linq;
using RestaurantCRM.AdminApp.Models;

namespace RestaurantCRM.AdminApp.Services.BanHang
{
    /// <summary>
    /// Chuyên trách xử lý tính toán tài chính cho đơn hàng:
    /// - Đơn giá hiệu lực sau khuyến mãi món / loại món (Tầng 1)
    /// - Điều kiện áp dụng và mức chiết khấu của voucher toàn đơn (Tầng 2)
    /// - Thuật toán Smart Best Deal tìm voucher toàn đơn tối ưu nhất
    /// - Tổng tiền hàng, chiết khấu và tổng thanh toán cuối cùng
    /// </summary>
    public class OrderCalculationService
    {
        public static int GetRemainingQuota(VoucherDto v)
        {
            if (v == null) return 0;
            int? limit = v.SoLuongToiDa ?? v.SoLuongToiThieu;
            if (!limit.HasValue || limit.Value <= 0) return int.MaxValue;
            int used = v.SoLuongDaDung ?? 0;
            return Math.Max(0, limit.Value - used);
        }

        /// <summary>
        /// Mức giảm (dùng cho 1 phần món và cho voucher toàn đơn), giống server HoaDonService.TinhMucGiamDonVi:
        /// tính % (chưa làm tròn) hoặc lấy số tiền giảm → áp trần GiamToiDa (cả 2 loại) → làm tròn 0 chữ số.
        /// </summary>
        private static decimal ComputeUnitDiscount(decimal basePrice, VoucherDto v)
        {
            decimal disc = 0m;
            if (v.PhanTramGiam.HasValue && v.PhanTramGiam.Value > 0)
                disc = basePrice * (decimal)v.PhanTramGiam.Value / 100m;
            else if (v.TienGiam.HasValue && v.TienGiam.Value > 0)
                disc = (decimal)v.TienGiam.Value;

            if (v.GiamToiDa.HasValue && v.GiamToiDa.Value > 0 && disc > (decimal)v.GiamToiDa.Value)
                disc = (decimal)v.GiamToiDa.Value;

            return Math.Round(Math.Max(0m, disc), 0);
        }

        /// <summary>
        /// Tính đơn giá bán thực tế của món ăn theo Tầng 1:
        /// Khi món vừa có voucher riêng (THEO_MON) vừa có voucher theo loại món (THEO_LOAI):
        /// -> Tự động so sánh và lấy mức giảm cao nhất Max(Món, Loại), KHÔNG cộng dồn.
        /// -> Chỉ xét các ưu đãi còn suất trong quỹ (Per-unit).
        /// -> Bảo vệ giá sàn (Floor margin): Đơn giá sau giảm không được thấp hơn giá vốn BOM.
        /// </summary>
        public (decimal effectivePrice, string promoText, decimal discountPerDish, string appliedVoucherCode) GetDishPriceInfo(
            MonAnDto mon, 
            IEnumerable<VoucherDto> vouchers)
        {
            var (effPrice, promoText, disc, bestVoucher) = GetBestDishVoucher(mon, vouchers, null);
            return (effPrice, promoText, disc, bestVoucher?.MaVoucher);
        }

        private (decimal effectivePrice, string promoText, decimal discountPerDish, VoucherDto bestVoucher) GetBestDishVoucher(
            MonAnDto mon,
            IEnumerable<VoucherDto> vouchers,
            Dictionary<string, int> remainingByKey)
        {
            if (mon == null) return (0m, null, 0m, null);
            decimal basePrice = mon.Gia;
            if (basePrice <= 0) return (0m, null, 0m, null);

            decimal maxDiscount = 0m;
            string bestPromoText = null;
            VoucherDto bestVoucher = null;

            // Giống server HoaDonService.ChonKhuyenMaiTang1TuDong: tìm mức giảm lớn nhất riêng cho THEO_MON và THEO_LOAI
            // (trong mỗi nhóm chỉ thay khi lớn hơn hẳn), bằng nhau thì ưu tiên THEO_MON.
            decimal discMon = 0m, discLoai = 0m;
            VoucherDto bestMon = null, bestLoai = null;

            if (vouchers != null)
            {
                foreach (var v in vouchers)
                {
                    if (v.TrangThai != "Đang áp dụng") continue;
                    bool isDishMatch = v.PhamViApDung == "THEO_MON"
                        && string.Equals(v.MaMon, mon.MaMonAn, StringComparison.OrdinalIgnoreCase);
                    bool isCatMatch = v.PhamViApDung == "THEO_LOAI"
                        && string.Equals(v.MaLoaiMon, mon.MaLoaiMon, StringComparison.OrdinalIgnoreCase);
                    if (!isDishMatch && !isCatMatch) continue;

                    string key = v.MaKmvoucher ?? v.MaVoucher ?? "";
                    int rem = remainingByKey != null
                        ? (remainingByKey.TryGetValue(key, out var r) ? r : 0)
                        : GetRemainingQuota(v);
                    if (rem <= 0) continue;

                    // Giá tối thiểu của món chỉ áp cho voucher THEO_LOAI (như server)
                    if (isCatMatch)
                    {
                        decimal minItemPrice = (decimal)(v.GiaTriDonToiThieu ?? 0);
                        if (minItemPrice > 0 && basePrice < minItemPrice) continue;
                    }

                    decimal disc = ComputeUnitDiscount(basePrice, v);
                    if (isDishMatch)
                    {
                        if (disc > discMon) { discMon = disc; bestMon = v; }
                    }
                    else if (disc > discLoai)
                    {
                        discLoai = disc; bestLoai = v;
                    }
                }
            }

            if (discMon >= discLoai && discMon > 0 && bestMon != null)
            {
                maxDiscount = discMon;
                bestVoucher = bestMon;
                bestPromoText = $"{bestMon.MaVoucher} (-{discMon:N0}đ)";
            }
            else if (discLoai > discMon && discLoai > 0 && bestLoai != null)
            {
                maxDiscount = discLoai;
                bestVoucher = bestLoai;
                bestPromoText = $"{bestLoai.MaVoucher} (Nhóm -{discLoai:N0}đ)";
            }

            // Chốt chặn giá vốn BOM chống bán lỗ trên đĩa món (giống server HoaDonService.PhanBoDongMonTang1):
            // giá vốn làm tròn 2 chữ số; chỉ chặn khi có giảm; mức giảm mới = Floor(giá gốc - giá vốn).
            decimal giaVonMon = Math.Round(mon.GiaVonUocTinh, 2);
            decimal effectivePrice = Math.Max(0m, basePrice - maxDiscount);
            if (maxDiscount > 0 && giaVonMon > 0 && effectivePrice < giaVonMon)
            {
                maxDiscount = Math.Max(0m, Math.Floor(basePrice - giaVonMon));
                effectivePrice = basePrice - maxDiscount;
            }

            // Server chỉ gắn mã KM cho dòng món khi mức giảm sau chốt chặn > 0
            if (maxDiscount <= 0)
            {
                bestVoucher = null;
                bestPromoText = null;
            }

            return (effectivePrice, bestPromoText, maxDiscount, bestVoucher);
        }

        /// <summary>
        /// Phân bổ quỹ suất ưu đãi (Per-unit) cho toàn bộ giỏ hàng POS.
        /// Nếu khách đặt 6 phần nhưng quỹ chỉ còn 5 suất -> DiscountedQuantity = 5, 1 phần còn lại tính nguyên giá.
        /// </summary>
        public bool AllocateCartPromotions(
            IList<CartItem> cart,
            IEnumerable<MonAnDto> allMonAn,
            IEnumerable<VoucherDto> vouchers)
        {
            if (cart == null || cart.Count == 0) return false;
            var monList = (allMonAn ?? Enumerable.Empty<MonAnDto>()).ToList();
            var voucherList = (vouchers ?? Enumerable.Empty<VoucherDto>()).ToList();

            var remainingByKey = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var v in voucherList)
            {
                if (v.TrangThai != "Đang áp dụng") continue;
                if (v.PhamViApDung != "THEO_MON" && v.PhamViApDung != "THEO_LOAI") continue;
                string key = v.MaKmvoucher ?? v.MaVoucher ?? "";
                if (!string.IsNullOrEmpty(key) && !remainingByKey.ContainsKey(key))
                {
                    remainingByKey[key] = GetRemainingQuota(v);
                }
            }

            bool changed = false;
            foreach (var item in cart)
            {
                var mon = monList.FirstOrDefault(m => m.MaMonAn == item.MaMon) ?? new MonAnDto
                {
                    MaMonAn = item.MaMon,
                    TenMonAn = item.Name,
                    Gia = item.BasePrice,
                    MaLoaiMon = item.MaLoaiMon,
                    GiaVonUocTinh = item.GiaVon,
                    SoLuongTon = item.MaxStock
                };

                var (effPrice, promoText, disc, bestVoucher) = GetBestDishVoucher(mon, voucherList, remainingByKey);
                int discountedQty = 0;
                string vCode = null;

                if (bestVoucher != null && disc > 0)
                {
                    string key = bestVoucher.MaKmvoucher ?? bestVoucher.MaVoucher ?? "";
                    int rem = remainingByKey.TryGetValue(key, out var r) ? r : 0;
                    discountedQty = Math.Min(item.Quantity, rem);
                    if (rem != int.MaxValue)
                        remainingByKey[key] = rem - discountedQty;
                    vCode = discountedQty > 0 ? bestVoucher.MaVoucher : null;
                }

                decimal finalPrice = discountedQty > 0 ? effPrice : item.BasePrice;
                string finalPromo = discountedQty > 0 ? promoText : null;

                if (item.Price != finalPrice || item.PromoInfo != finalPromo || item.AppliedVoucherCode != vCode
                    || item.DiscountedQuantity != discountedQty)
                {
                    item.Price = finalPrice;
                    item.PromoInfo = finalPromo;
                    item.AppliedVoucherCode = vCode;
                    item.DiscountedQuantity = discountedQty;
                    changed = true;
                }
            }

            return changed;
        }

        /// <summary>
        /// Đánh giá Voucher toàn đơn (TOAN_DON) dựa trên Subtotal sau khi đã giảm giá món/loại món (Tầng 1).
        /// Chốt chặn an toàn giá vốn (Floor Margin): Không để tổng tiền sau giảm thấp hơn tổng giá vốn BOM.
        /// </summary>
        public (bool isEligible, decimal discount, decimal missingAmount) EvaluateVoucher(VoucherDto v, decimal subTotalAfterTier1, IEnumerable<CartItem> cart)
        {
            if (v == null || subTotalAfterTier1 <= 0) return (false, 0m, 0m);

            string scope = string.IsNullOrEmpty(v.PhamViApDung) ? "TOAN_DON" : v.PhamViApDung;
            if (scope != "TOAN_DON") return (false, 0m, 0m);

            decimal minOrder = (decimal)(v.GiaTriDonToiThieu ?? 0);
            if (subTotalAfterTier1 < minOrder)
            {
                return (false, 0m, minOrder - subTotalAfterTier1);
            }

            // Giống server HoaDonService.ApplyVoucherAsync: cùng công thức mức giảm, rồi không vượt tổng tiền hàng
            decimal discount = ComputeUnitDiscount(subTotalAfterTier1, v);

            if (discount > subTotalAfterTier1) discount = subTotalAfterTier1;

            // Chốt chặn bảo vệ giá vốn (Floor Margin) cho nhà hàng (giá vốn từng món làm tròn 2 chữ số như server)
            if (cart != null)
            {
                decimal totalCogs = cart.Sum(x => Math.Round(x.GiaVon, 2) * x.Quantity);
                if (totalCogs > 0 && (subTotalAfterTier1 - discount) < totalCogs)
                {
                    decimal safeDiscount = Math.Max(0m, subTotalAfterTier1 - totalCogs);
                    if (discount > safeDiscount)
                    {
                        discount = Math.Round(safeDiscount, 0);
                    }
                }
            }

            return (true, discount, 0m);
        }

        /// <summary>
        /// Thuật toán Smart Best Deal: Tự động tìm voucher toàn đơn có mức chiết khấu cao nhất đã đủ điều kiện.
        /// </summary>
        public (VoucherDto bestVoucher, decimal bestDiscount) FindBestVoucher(decimal subTotalAfterTier1, IEnumerable<VoucherDto> vouchers, IEnumerable<CartItem> cart = null)
        {
            if (vouchers == null || subTotalAfterTier1 <= 0) return (null, 0m);
            var activeOrderVouchers = vouchers.Where(v => v.TrangThai == "Đang áp dụng" 
                && (string.IsNullOrEmpty(v.PhamViApDung) || v.PhamViApDung == "TOAN_DON")).ToList();

            VoucherDto best = null;
            decimal maxDiscount = 0m;

            foreach (var v in activeOrderVouchers)
            {
                var (isEligible, discount, _) = EvaluateVoucher(v, subTotalAfterTier1, cart);
                if (isEligible && discount > maxDiscount)
                {
                    maxDiscount = discount;
                    best = v;
                }
            }

            return (best, maxDiscount);
        }

        /// <summary>
        /// Tính toán tổng tiền hàng, số tiền giảm voucher hóa đơn và tổng thanh toán cuối cùng.
        /// </summary>
        public (decimal subTotal, decimal voucherDiscount, decimal finalTotal) CalculateTotals(IEnumerable<CartItem> cart, VoucherDto appliedVoucher)
        {
            if (cart == null) return (0m, 0m, 0m);
            decimal subTotal = cart.Sum(x => x.LineTotal);
            decimal voucherDiscount = 0m;

            if (appliedVoucher != null)
            {
                var (isEligible, disc, _) = EvaluateVoucher(appliedVoucher, subTotal, cart);
                if (isEligible) voucherDiscount = disc;
            }

            decimal finalTotal = Math.Max(0, subTotal - voucherDiscount);
            return (subTotal, voucherDiscount, finalTotal);
        }
    }
}
