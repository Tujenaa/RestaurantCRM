using System;
using System.Collections.Generic;
using System.Linq;
using RestaurantCRM.AdminApp.Models;

namespace RestaurantCRM.AdminApp.Services.BanHang
{
    /// <summary>
    /// Phép tính phụ trợ hiển thị trên POS. KHÔNG dùng để tính tiền giỏ hàng:
    /// giá từng phần, quỹ suất ưu đãi món/loại món và tổng thanh toán đều lấy từ server (api/HoaDon/TinhTienGioHang).
    /// - Giá gợi ý trên thẻ món ở thực đơn (1 phần, chưa xét quỹ suất đã dùng trong giỏ)
    /// - Gợi ý / lọc voucher toàn đơn (Smart Best Deal) theo tiền hàng server trả về
    /// </summary>
    public class OrderCalculationService
    {
        public static int GetRemainingQuota(VoucherDto v)
        {
            if (v == null) return 0;
            int? limit = v.SoLuongToiDa;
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
        /// Giá gợi ý cho 1 phần món trên thẻ thực đơn (CHỈ HIỂN THỊ, không dùng tính tiền giỏ hàng):
        /// mức giảm lớn nhất giữa ưu đãi theo món và theo loại món còn suất, có chốt chặn giá vốn BOM.
        /// </summary>
        public (decimal effectivePrice, string promoText, decimal discountPerDish, string appliedVoucherCode) GetDishPriceInfo(
            MonAnDto mon,
            IEnumerable<VoucherDto> vouchers)
        {
            if (mon == null) return (0m, null, 0m, null);
            decimal basePrice = mon.Gia;
            if (basePrice <= 0) return (0m, null, 0m, null);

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
                    if (GetRemainingQuota(v) <= 0) continue;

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

            decimal maxDiscount = 0m;
            VoucherDto bestVoucher = null;
            string bestPromoText = null;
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

            decimal giaVonMon = Math.Round(mon.GiaVonUocTinh, 2);
            decimal effectivePrice = Math.Max(0m, basePrice - maxDiscount);
            if (maxDiscount > 0 && giaVonMon > 0 && effectivePrice < giaVonMon)
            {
                maxDiscount = Math.Max(0m, Math.Floor(basePrice - giaVonMon));
                effectivePrice = basePrice - maxDiscount;
            }

            if (maxDiscount <= 0)
            {
                bestVoucher = null;
                bestPromoText = null;
            }

            return (effectivePrice, bestPromoText, maxDiscount, bestVoucher?.MaVoucher);
        }

        /// <summary>
        /// Ước tính điều kiện &amp; mức giảm voucher toàn đơn (TOAN_DON) theo tiền hàng sau ưu đãi món (do server tính).
        /// Chỉ dùng để gợi ý / lọc mã; số tiền giảm thật hiển thị và thu lấy từ server.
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

            decimal discount = ComputeUnitDiscount(subTotalAfterTier1, v);
            if (discount > subTotalAfterTier1) discount = subTotalAfterTier1;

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
        /// Smart Best Deal: gợi ý voucher toàn đơn có mức chiết khấu ước tính cao nhất đã đủ điều kiện.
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
    }
}
