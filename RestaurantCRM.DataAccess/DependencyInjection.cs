using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.DataAccess.Data;
using RestaurantCRM.DataAccess.Repositories;

namespace RestaurantCRM.DataAccess;

public static class DependencyInjection
{
    /// <summary>
    /// Đăng ký DbContext, Unit of Work và các repository (Scoped: cùng một DbContext/giao dịch trong một request).
    /// </summary>
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<RestaurantCrmContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<ISaoLuuCsdl, SqlServerSaoLuuCsdl>();
        services.AddSingleton<ITepExcel, RestaurantCRM.DataAccess.TepTin.ClosedXmlTepExcel>();
        services.AddSingleton<ITepPdf, RestaurantCRM.DataAccess.TepTin.MigraDocTepPdf>();
        services.AddScoped<IMaChungTuRepository, MaChungTuRepository>();
        services.AddScoped<ILoaiMonRepository, LoaiMonRepository>();
        services.AddScoped<INhaCungCapRepository, NhaCungCapRepository>();
        services.AddScoped<INguyenLieuRepository, NguyenLieuRepository>();
        services.AddScoped<INhanVienRepository, NhanVienRepository>();
        services.AddScoped<IVaiTroRepository, VaiTroRepository>();
        services.AddScoped<IKhachHangRepository, KhachHangRepository>();
        services.AddScoped<IKhaoSatRepository, KhaoSatRepository>();
        services.AddScoped<IMonAnRepository, MonAnRepository>();
        services.AddScoped<IDanhGiaRepository, DanhGiaRepository>();
        services.AddScoped<IKhoRepository, KhoRepository>();
        services.AddScoped<IPhieuNhapRepository, PhieuNhapRepository>();
        services.AddScoped<IKhuyenMaiRepository, KhuyenMaiRepository>();
        services.AddScoped<IHoaDonRepository, HoaDonRepository>();
        services.AddScoped<IThongKeRepository, ThongKeRepository>();
        return services;
    }
}
