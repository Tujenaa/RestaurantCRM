using System;
using System.Collections.Generic;

namespace RestaurantCRM.BusinessLogic.Models;

/// <summary>
/// Sổ kho: mỗi thay đổi tồn kho nguyên liệu là đúng 1 dòng (không sửa / xóa dòng đã ghi).
/// SoLuong &gt; 0 là vào kho, &lt; 0 là ra kho; TonSau là tồn ngay sau biến động.
/// Loai: NHAP, XUAT_BAN, HOAN_HUY, KIEM_KE (xem <see cref="LoaiBienDongKho"/>).
/// Hàng chỉ vào kho qua phiếu nhập, chỉ ra kho qua bán hàng; kiểm kê để sửa khi lệch thực tế.
/// </summary>
public partial class LichSuKho
{
    public string MaLichSu { get; set; } = null!;

    public string MaNguyenLieu { get; set; } = null!;

    public string Loai { get; set; } = null!;

    public decimal SoLuong { get; set; }

    public decimal TonSau { get; set; }

    public double? DonGia { get; set; }

    public string? MaChungTu { get; set; }

    public string? MaNhanVien { get; set; }

    public DateTime ThoiGian { get; set; }

    public string? GhiChu { get; set; }

    public virtual NguyenLieu MaNguyenLieuNavigation { get; set; } = null!;

    public virtual NhanVien? MaNhanVienNavigation { get; set; }
}

/// <summary>Các giá trị hợp lệ của cột LICH_SU_KHO.loai (khớp CHECK constraint trong CSDL).</summary>
public static class LoaiBienDongKho
{
    public const string Nhap = "NHAP";
    public const string XuatBan = "XUAT_BAN";
    public const string HoanHuy = "HOAN_HUY";
    public const string KiemKe = "KIEM_KE";
}
