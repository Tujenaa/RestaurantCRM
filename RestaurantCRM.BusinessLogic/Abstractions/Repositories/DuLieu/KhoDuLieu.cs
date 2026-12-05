namespace RestaurantCRM.BusinessLogic.Abstractions.Repositories
{
    /// <summary>Số liệu tồn kho mới nhất của 1 nguyên liệu, đọc ngay sau khi khóa dòng (trước là record riêng trong KhoService).</summary>
    public sealed record TonKhoHienTai(
        string Ma, string Ten, string DonVi, decimal Ton,
        double GiaVonBinhQuan, double GiaNhapGanNhat, string? TrangThai)
    {
        /// <summary>Giá vốn dùng để xuất kho: bình quân; nguyên liệu chưa từng nhập thì lấy giá nhập gần nhất.</summary>
        public double GiaVon => GiaVonBinhQuan > 0 ? GiaVonBinhQuan : GiaNhapGanNhat;
    }
}
