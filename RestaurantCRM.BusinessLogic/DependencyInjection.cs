using Microsoft.Extensions.DependencyInjection;

namespace RestaurantCRM.BusinessLogic;

public static class DependencyInjection
{
    /// <summary>Đăng ký các service nghiệp vụ (Scoped: dùng chung DbContext/transaction trong một request).</summary>
    public static IServiceCollection AddBusinessLogic(this IServiceCollection services)
    {
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.ILoaiMonService, RestaurantCRM.BusinessLogic.Services.LoaiMonService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IMonAnService, RestaurantCRM.BusinessLogic.Services.MonAnService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IAdminMonAnService, RestaurantCRM.BusinessLogic.Services.AdminMonAnService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.INhaCungCapService, RestaurantCRM.BusinessLogic.Services.NhaCungCapService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.INguyenLieuService, RestaurantCRM.BusinessLogic.Services.NguyenLieuService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IKhoService, RestaurantCRM.BusinessLogic.Services.KhoService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IPhieuNhapService, RestaurantCRM.BusinessLogic.Services.PhieuNhapService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IKhachHangService, RestaurantCRM.BusinessLogic.Services.KhachHangService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IAdminKhachHangService, RestaurantCRM.BusinessLogic.Services.AdminKhachHangService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.INhanVienService, RestaurantCRM.BusinessLogic.Services.NhanVienService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IVaiTroService, RestaurantCRM.BusinessLogic.Services.VaiTroService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IAuthService, RestaurantCRM.BusinessLogic.Services.AuthService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IKiemTraQuyenService, RestaurantCRM.BusinessLogic.Services.KiemTraQuyenService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IKhuyenMaiService, RestaurantCRM.BusinessLogic.Services.KhuyenMaiService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IAdminKhuyenMaiService, RestaurantCRM.BusinessLogic.Services.AdminKhuyenMaiService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IHoaDonService, RestaurantCRM.BusinessLogic.Services.HoaDonService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IAdminHoaDonService, RestaurantCRM.BusinessLogic.Services.AdminHoaDonService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IDanhGiaService, RestaurantCRM.BusinessLogic.Services.DanhGiaService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IAdminDanhGiaService, RestaurantCRM.BusinessLogic.Services.AdminDanhGiaService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IKhaoSatService, RestaurantCRM.BusinessLogic.Services.KhaoSatService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.ISoThichService, RestaurantCRM.BusinessLogic.Services.SoThichService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IAdminKhaoSatService, RestaurantCRM.BusinessLogic.Services.AdminKhaoSatService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IThongKeService, RestaurantCRM.BusinessLogic.Services.ThongKeService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IBackupService, RestaurantCRM.BusinessLogic.Services.BackupService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.IXuatFileService, RestaurantCRM.BusinessLogic.Services.XuatFileService>();
        services.AddScoped<RestaurantCRM.BusinessLogic.Services.INhapExcelService, RestaurantCRM.BusinessLogic.Services.NhapExcelService>();
        return services;
    }
}
