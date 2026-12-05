using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RestaurantCRM.Web.Models;

public class GioHangItemViewModel
{
    public string MaMon { get; set; } = "";
    public string? MaLoaiMon { get; set; }
    public string TenMon { get; set; } = "";
    public string DuongDanAnh { get; set; } = "/images/default.jpg";

    // Đơn giá gốc chưa giảm
    public decimal DonGiaGoc { get; set; }

    // Đơn giá sau khi áp dụng khuyến mãi món / loại món
    public decimal DonGiaSauGiam { get; set; }

    // Đơn giá bán (giữ lại để tương thích ngược)
    public decimal DonGia
    {
        get => DonGiaSauGiam > 0 ? DonGiaSauGiam : DonGiaGoc;
        set
        {
            if (DonGiaGoc <= 0) DonGiaGoc = value;
            if (DonGiaSauGiam <= 0) DonGiaSauGiam = value;
        }
    }

    public int SoLuong { get; set; }

    // Số phần thực tế được áp giảm giá theo quỹ suất ưu đãi (đồng bộ từ Server)
    [JsonIgnore] public int? SoLuongDuocGiam { get; set; }
    [JsonIgnore] public decimal? TienGiamServer { get; set; }
    [JsonIgnore] public decimal? ThanhTienServer { get; set; }

    // Chiết khấu trên 1 phần món ăn
    public decimal ChietKhau => Math.Max(0, (DonGiaGoc > 0 ? DonGiaGoc : DonGia) - (DonGiaSauGiam > 0 ? DonGiaSauGiam : DonGia));

    // Số phần hiệu lực được giảm giá
    public int SoSuatGiamHieuLuc => SoLuongDuocGiam.HasValue
        ? Math.Clamp(SoLuongDuocGiam.Value, 0, SoLuong)
        : (ChietKhau > 0 ? SoLuong : 0);

    // Tổng tiền chiết khấu của dòng món này
    public decimal TongChietKhau => TienGiamServer ?? (ChietKhau * SoSuatGiamHieuLuc);

    // Có khuyến mãi hay không
    public bool CoKhuyenMai => ChietKhau > 0 && SoSuatGiamHieuLuc > 0;

    // Có bị tách giá do vượt quỹ suất ưu đãi hay không (VD: 5 phần giảm + 1 phần nguyên giá)
    public bool CoTachGia => CoKhuyenMai && SoSuatGiamHieuLuc < SoLuong;

    // Tỉ lệ % giảm giá
    public decimal PhanTramGiam => (CoKhuyenMai && DonGiaGoc > 0) ? Math.Round((ChietKhau / DonGiaGoc) * 100) : 0;

    // Thành tiền = phần được giảm + phần nguyên giá
    public decimal ThanhTien => ThanhTienServer ?? (
        (DonGiaSauGiam > 0 ? DonGiaSauGiam : DonGia) * SoSuatGiamHieuLuc
        + (DonGiaGoc > 0 ? DonGiaGoc : DonGia) * Math.Max(0, SoLuong - SoSuatGiamHieuLuc));

    // Khách hàng có chọn món này để đặt hay không (lưu cùng giỏ hàng)
    public bool DuocChon { get; set; } = true;

    // Trạng thái khả dụng thực tế, được làm mới mỗi lần tải trang giỏ hàng / thanh toán
    [JsonIgnore] public bool KhaDung { get; set; } = true;
    [JsonIgnore] public string? TrangThaiMon { get; set; }
    [JsonIgnore] public int SoLuongToiDa { get; set; } = 99;
}

public class GioHangViewModel
{
    public List<GioHangItemViewModel> Items { get; set; } = new();
    public List<GioHangItemViewModel> ItemsDaChon => Items.Where(x => x.DuocChon && x.KhaDung).ToList();
    public int SoMonKhaDung => Items.Count(x => x.KhaDung);
    public bool DaChonTatCa => SoMonKhaDung > 0 && Items.Where(x => x.KhaDung).All(x => x.DuocChon);
    public string? MaVoucher { get; set; }
    public decimal GiamGia { get; set; }

    // Mã đã áp trước đó nhưng lần tải này server báo không còn hợp lệ → đã tự gỡ; chỉ để hiển thị cảnh báo
    public string? ThongBaoVoucherBiGo { get; set; }

    // Tổng tiền theo giá gốc của các món được chọn
    public decimal TongTienGoc => ItemsDaChon.Sum(x => (x.DonGiaGoc > 0 ? x.DonGiaGoc : x.DonGia) * x.SoLuong);

    // Tổng tiền chiết khấu món/loại món của các món được chọn
    public decimal TongChietKhauMon => ItemsDaChon.Sum(x => x.TongChietKhau);

    // Tạm tính (sau khi trừ chiết khấu món/loại món)
    public decimal TamTinh => ItemsDaChon.Sum(x => x.ThanhTien);
    public decimal TongThanhToan => Math.Max(0, TamTinh - GiamGia);
}

public class GioHangPageViewModel
{
    public GioHangViewModel GioHang { get; set; } = new();
    public List<VoucherViewModel> AvailableVouchers { get; set; } = new();
}

public class CheckoutPageViewModel
{
    public GioHangViewModel GioHang { get; set; } = new();
    public DatHangViewModel DatHang { get; set; } = new();
    public List<VoucherViewModel> AvailableVouchers { get; set; } = new();
}

public class CapNhatSoLuongViewModel
{
    [Required]
    public string MaMon { get; set; } = "";
    [Range(0, 9999)]
    public int SoLuong { get; set; }
}

public class ApDungVoucherViewModel
{
    [StringLength(30)]
    public string? MaVoucher { get; set; }
    public string? ReturnUrl { get; set; }
}
