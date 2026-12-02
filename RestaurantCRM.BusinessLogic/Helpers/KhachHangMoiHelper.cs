using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Abstractions.Repositories;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.Models;

namespace RestaurantCRM.BusinessLogic.Helpers
{
    public static class KhachHangMoiHelper
    {
        private const int SoLanThuToiDa = 3;

        /// <summary>
        /// Gán mã mới cho khách hàng rồi lưu. Nếu 2 yêu cầu cùng lúc sinh trùng mã thì sinh lại và thử lại.
        /// Trả về null khi lưu thành công, ngược lại trả về thông báo lỗi tiếng Việt.
        /// </summary>
        public static async Task<string?> LuuKhachHangMoiAsync(IKhachHangRepository khachHangRepo, IMaChungTuRepository maChungTu, IUnitOfWork uow, KhachHang khachHang)
        {
            for (int lan = 1; lan <= SoLanThuToiDa; lan++)
            {
                await using var tx = await uow.BatDauGiaoDichAsync();
                khachHang.MaKhachHang = await CodeGenerator.GenerateMaKhachHangAsync(maChungTu);
                khachHangRepo.Them(khachHang);
                try
                {
                    await uow.LuuAsync();
                    await tx.CommitAsync();
                    return null;
                }
                catch (TrungKhoaException)
                {
                    await tx.RollbackAsync();
                    // Bỏ bản ghi đang chờ lưu khỏi context trước khi thử lại hoặc báo lỗi
                    khachHangRepo.Xoa(khachHang);

                    bool trungMa = await khachHangRepo.TrungMaAsync(khachHang);
                    if (!trungMa)
                    {
                        return "Email hoặc số điện thoại đã được sử dụng.";
                    }
                }
            }

            return "Hệ thống đang bận, không thể tạo mã khách hàng. Vui lòng thử lại.";
        }
    }
}
