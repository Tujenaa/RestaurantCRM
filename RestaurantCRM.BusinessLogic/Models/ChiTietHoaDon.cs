using System;
using System.Collections.Generic;

namespace RestaurantCRM.BusinessLogic.Models;

public partial class ChiTietHoaDon
{
    public string MaChiTiet { get; set; } = null!;

    public string? MaHoaDon { get; set; }

    public string? MaMon { get; set; }

    public string? MaKmsp { get; set; }

    public string? MaKmLoai { get; set; }

    public string? TenMon { get; set; }

    public int? SoLuong { get; set; }

    public double? DonGiaGoc { get; set; }

    public double? TienGiamMon { get; set; }

    public double? DonGiaSauGiam { get; set; }

    public double? ThanhTien { get; set; }

    /// <summary>Giá vốn 1 phần tại thời điểm bán (theo giá vốn bình quân nguyên liệu lúc xuất kho).</summary>
    public double? GiaVon { get; set; }

    public virtual HoaDon? MaHoaDonNavigation { get; set; }

    public virtual KmTheoSp? MaKmspNavigation { get; set; }

    public virtual KmTheoLoai? MaKmLoaiNavigation { get; set; }

    public virtual MonAn? MaMonNavigation { get; set; }
}
