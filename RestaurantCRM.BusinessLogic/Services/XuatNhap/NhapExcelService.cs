using RestaurantCRM.Shared;
using System.Globalization;
using System.Text.RegularExpressions;
using RestaurantCRM.BusinessLogic.Abstractions;
using RestaurantCRM.BusinessLogic.Common;
using RestaurantCRM.BusinessLogic.DTOs;
using RestaurantCRM.BusinessLogic.Helpers;
using RestaurantCRM.BusinessLogic.Models;

namespace RestaurantCRM.BusinessLogic.Services
{
    /// <summary>
    /// Nhập danh mục hàng loạt từ file Excel (AdminNhapExcelController).
    /// Loại hỗ trợ: <c>nguyen-lieu</c>, <c>mon-an</c>, <c>nha-cung-cap</c>.
    /// Mỗi dòng hợp lệ được thêm qua đúng service nghiệp vụ của danh mục đó (cùng ràng buộc như thêm tay).
    /// </summary>
    public interface INhapExcelService
    {
        Task<KetQua<TepKetQua>> TaiMauAsync(string loai);
        Task<KetQua<NhapExcelXemTruoc>> XemTruocAsync(string loai, Stream tep);
        Task<KetQua<NhapExcelKetQua>> NhapAsync(string loai, Stream tep);
    }

    public class NhapExcelService : INhapExcelService
    {
        public const string LoaiNguyenLieu = "nguyen-lieu";
        public const string LoaiMonAn = "mon-an";
        public const string LoaiNhaCungCap = "nha-cung-cap";

        private const int ToiDaDongDuLieu = 1000;
        private const int SoDongTimTieuDe = 10;

        private sealed record CotNhap(string TieuDe, bool BatBuoc, KieuCot Kieu = KieuCot.Chu);

        private sealed record LoaiNhap(string Ma, string TenDanhMuc, CotNhap[] Cot, string HuongDan);

        private static readonly Dictionary<string, LoaiNhap> CacLoai = new(StringComparer.OrdinalIgnoreCase)
        {
            [LoaiNguyenLieu] = new(LoaiNguyenLieu, "nguyên liệu", new[]
            {
                new CotNhap("Tên nguyên liệu", true),
                new CotNhap("Đơn vị tính", true),
                new CotNhap("Tồn tối thiểu", false, KieuCot.So),
                new CotNhap("Giá nhập tham khảo", false, KieuCot.So),
            }, "Cột có dấu * là bắt buộc. Tồn kho luôn bắt đầu từ 0 (nhập hàng qua phiếu nhập)."),
            [LoaiMonAn] = new(LoaiMonAn, "món ăn", new[]
            {
                new CotNhap("Tên món", true),
                new CotNhap("Loại món", true),
                new CotNhap("Đơn giá", true, KieuCot.So),
                new CotNhap("Mô tả", false),
                new CotNhap("Định lượng", true),
            }, "Cột có dấu * là bắt buộc. Định lượng ghi dạng \"Tên nguyên liệu: số lượng; ...\" theo đơn vị tính của nguyên liệu. Ảnh món thêm sau trong màn hình Món ăn."),
            [LoaiNhaCungCap] = new(LoaiNhaCungCap, "nhà cung cấp", new[]
            {
                new CotNhap("Tên nhà cung cấp", true),
                new CotNhap("Số điện thoại", false),
                new CotNhap("Địa chỉ", false),
                new CotNhap("Email", false),
            }, "Cột có dấu * là bắt buộc. Số điện thoại gồm 10 số, bắt đầu bằng 0."),
        };

        private readonly ITepExcel _excel;
        private readonly INguyenLieuService _nguyenLieu;
        private readonly IAdminMonAnService _monAn;
        private readonly ILoaiMonService _loaiMon;
        private readonly INhaCungCapService _nhaCungCap;

        public NhapExcelService(ITepExcel excel, INguyenLieuService nguyenLieu, IAdminMonAnService monAn,
            ILoaiMonService loaiMon, INhaCungCapService nhaCungCap)
        {
            _excel = excel;
            _nguyenLieu = nguyenLieu;
            _monAn = monAn;
            _loaiMon = loaiMon;
            _nhaCungCap = nhaCungCap;
        }

        // ── File mẫu ────────────────────────────────────────────────────────────────

        public async Task<KetQua<TepKetQua>> TaiMauAsync(string loai)
        {
            if (!CacLoai.TryGetValue(loai ?? "", out var l)) return KetQua.NotFound("Loại dữ liệu nhập không hợp lệ.");

            var bang = new BangDuLieu
            {
                TieuDe = "Mẫu nhập " + l.TenDanhMuc,
                PhuDe = l.HuongDan + " Xóa dòng ví dụ trước khi nhập.",
                Cot = l.Cot.Select(c => new CotDuLieu { TieuDe = c.TieuDe + (c.BatBuoc ? " *" : ""), Kieu = c.Kieu }).ToList(),
                Dong = new List<List<string?>> { await DongViDuAsync(l.Ma) }
            };
            var tenFile = "Mau_nhap_" + VanBan.BoDau(l.TenDanhMuc).Replace(' ', '_') + ".xlsx";
            return KetQua.Ok(new TepKetQua(_excel.Ghi(bang), tenFile, XuatFileService.MimeExcel));
        }

        private async Task<List<string?>> DongViDuAsync(string loai)
        {
            switch (loai)
            {
                case LoaiNguyenLieu:
                    return new List<string?> { "Thịt bò", "kg", "2", "250000" };
                case LoaiMonAn:
                    // Lấy loại món / nguyên liệu có thật để dòng ví dụ nhập thử được ngay
                    var loaiMon = (await _loaiMon.DanhSachQuanTriAsync()).FirstOrDefault()?.TenLoaiMon ?? "Món chính";
                    var nls = (await _nguyenLieu.DanhSachAsync("Active")).Take(2).ToList();
                    var dl = nls.Count > 0
                        ? string.Join("; ", nls.Select(n => $"{n.TenNguyenLieu}: {(DonViTinhHelper.ChoPhepSoLe(n.DonViTinh) ? "0.2" : "1")}"))
                        : "Thịt bò: 0.15; Bánh phở: 0.2";
                    return new List<string?> { "Món ví dụ (đổi tên)", loaiMon, "55000", "Mô tả ngắn", dl };
                default:
                    return new List<string?> { "Công ty Thực phẩm ABC", "0901234567", "12 Lê Lợi, Q.1, TP.HCM", "lienhe@abc.vn" };
            }
        }

        // ── Đọc thử ─────────────────────────────────────────────────────────────────

        public async Task<KetQua<NhapExcelXemTruoc>> XemTruocAsync(string loai, Stream tep)
        {
            var pt = await PhanTichAsync(loai, tep);
            if (pt.Loi != null) return KetQua.BadRequest(pt.Loi);

            var dong = pt.Dong.Select(d => d.KetQua()).ToList();
            return KetQua.Ok(new NhapExcelXemTruoc
            {
                Loai = pt.Loai!.Ma,
                Cot = pt.Loai.Cot.Select(c => c.TieuDe).ToList(),
                Dong = dong,
                SoHopLe = dong.Count(d => d.HopLe),
                SoLoi = dong.Count(d => !d.HopLe)
            });
        }

        // ── Nhập ────────────────────────────────────────────────────────────────────

        public async Task<KetQua<NhapExcelKetQua>> NhapAsync(string loai, Stream tep)
        {
            // Đọc và kiểm tra lại toàn bộ file ở server (không dựa vào kết quả xem trước của client)
            var pt = await PhanTichAsync(loai, tep);
            if (pt.Loi != null) return KetQua.BadRequest(pt.Loi);
            if (pt.Dong.All(d => d.Loi != null))
                return KetQua.BadRequest("File không có dòng hợp lệ nào để nhập.");

            bool dungLai = false;
            foreach (var d in pt.Dong)
            {
                if (d.Loi != null) continue;
                if (dungLai)
                {
                    d.Loi = "Chưa nhập: đã dừng do lỗi hệ thống ở dòng trước.";
                    continue;
                }
                try
                {
                    d.Loi = await ThemAsync(pt.Loai!.Ma, d.YeuCau!);
                }
                catch (Exception ex)
                {
                    // Lỗi CSDL bất thường: dừng để không lưu dồn trạng thái lỗi sang các dòng sau
                    d.Loi = "Lỗi hệ thống: " + ex.Message;
                    dungLai = true;
                }
            }

            var dong = pt.Dong.Select(d => d.KetQua()).ToList();
            return KetQua.Ok(new NhapExcelKetQua
            {
                Loai = pt.Loai!.Ma,
                Cot = pt.Loai.Cot.Select(c => c.TieuDe).ToList(),
                Dong = dong,
                ThanhCong = dong.Count(x => x.HopLe),
                ThatBai = dong.Count(x => !x.HopLe)
            });
        }

        /// <summary>Thêm 1 dòng qua service nghiệp vụ; trả null nếu thành công, ngược lại là lý do lỗi.</summary>
        private async Task<string?> ThemAsync(string loai, object yeuCau)
        {
            switch (yeuCau)
            {
                case NguyenLieuRequest nl:
                    return LoiCua(await _nguyenLieu.ThemAsync(nl));
                case TaoMonAnRequest mon:
                    return LoiCua(await _monAn.ThemAsync(mon));
                case NhaCungCap ncc:
                    return LoiCua(await _nhaCungCap.ThemAsync(ncc));
                default:
                    throw new InvalidOperationException("Loại dữ liệu nhập không hỗ trợ: " + loai);
            }
        }

        private static string? LoiCua<T>(KetQua<T> kq) =>
            kq.ThanhCong ? null : (kq.ThongBao ?? kq.NoiDungLoi?.ToString() ?? "Không thêm được.");

        // ── Phân tích file ──────────────────────────────────────────────────────────

        private sealed class DongPhanTich
        {
            public int SoDong;
            public string[] GiaTri = Array.Empty<string>();
            public string? Loi;
            public object? YeuCau;

            public DongNhapExcel KetQua() => new()
            {
                SoDong = SoDong,
                GiaTri = GiaTri.ToList(),
                HopLe = Loi == null,
                Loi = Loi
            };
        }

        private sealed class KetQuaPhanTich
        {
            public string? Loi;
            public LoaiNhap? Loai;
            public List<DongPhanTich> Dong = new();
        }

        private async Task<KetQuaPhanTich> PhanTichAsync(string loai, Stream tep)
        {
            var kq = new KetQuaPhanTich();
            if (!CacLoai.TryGetValue(loai ?? "", out var l))
            {
                kq.Loi = "Loại dữ liệu nhập không hợp lệ.";
                return kq;
            }
            kq.Loai = l;

            List<(int SoDong, string[] GiaTri)> rows;
            try
            {
                rows = _excel.Doc(tep, SoDongTimTieuDe + ToiDaDongDuLieu + 1);
            }
            catch (InvalidDataException)
            {
                kq.Loi = "File không đúng định dạng Excel (.xlsx) hoặc đã bị hỏng.";
                return kq;
            }

            // Tìm dòng tiêu đề trong vài dòng đầu (file mẫu có dòng tiêu đề lớn + hướng dẫn ở trên)
            int viTriTieuDe = -1;
            int[] chiSo = Array.Empty<int>();
            for (int i = 0; i < Math.Min(SoDongTimTieuDe, rows.Count) && viTriTieuDe < 0; i++)
            {
                var khoa = rows[i].GiaTri.Select(VanBan.Khoa).ToList();
                var cs = l.Cot.Select(c => khoa.IndexOf(VanBan.Khoa(c.TieuDe))).ToArray();
                if (l.Cot.Select((c, j) => !c.BatBuoc || cs[j] >= 0).All(x => x))
                {
                    viTriTieuDe = i;
                    chiSo = cs;
                }
            }
            if (viTriTieuDe < 0)
            {
                kq.Loi = "Không tìm thấy dòng tiêu đề cột. File cần có các cột: "
                         + string.Join(", ", l.Cot.Where(c => c.BatBuoc).Select(c => "\"" + c.TieuDe + "\""))
                         + ". Hãy tải file mẫu và điền theo mẫu.";
                return kq;
            }

            foreach (var (soDong, giaTri) in rows.Skip(viTriTieuDe + 1))
            {
                var gt = chiSo.Select(c => c >= 0 && c < giaTri.Length ? (giaTri[c] ?? "").Trim() : "").ToArray();
                if (gt.All(string.IsNullOrEmpty)) continue;
                kq.Dong.Add(new DongPhanTich { SoDong = soDong, GiaTri = gt });
            }
            if (kq.Dong.Count == 0)
            {
                kq.Loi = "File không có dòng dữ liệu nào bên dưới dòng tiêu đề.";
                return kq;
            }
            if (kq.Dong.Count > ToiDaDongDuLieu)
            {
                kq.Loi = $"Mỗi lần chỉ nhập tối đa {ToiDaDongDuLieu:N0} dòng.";
                return kq;
            }

            switch (l.Ma)
            {
                case LoaiNguyenLieu: await KiemTraNguyenLieuAsync(kq.Dong); break;
                case LoaiMonAn: await KiemTraMonAnAsync(kq.Dong); break;
                case LoaiNhaCungCap: await KiemTraNhaCungCapAsync(kq.Dong); break;
            }
            return kq;
        }

        private async Task KiemTraNguyenLieuAsync(List<DongPhanTich> dong)
        {
            var daCo = new HashSet<string>((await _nguyenLieu.DanhSachAsync(null)).Select(n => VanBan.ChuanTen(n.TenNguyenLieu)));
            var trongFile = new HashSet<string>();
            foreach (var d in dong)
            {
                string ten = d.GiaTri[0], dvt = d.GiaTri[1], tonTxt = d.GiaTri[2], giaTxt = d.GiaTri[3];
                d.Loi = BatBuoc(ten, "Tên nguyên liệu", 150)
                        ?? BatBuoc(dvt, "Đơn vị tính", 30)
                        ?? TrungTen(ten, daCo, trongFile, "Nguyên liệu");
                decimal ton = 0, gia = 0;
                if (d.Loi == null && tonTxt != "" && (!DocSo(tonTxt, out ton) || ton < 0 || decimal.Round(ton, 2) != ton))
                    d.Loi = "Tồn tối thiểu phải là số >= 0, tối đa 2 chữ số thập phân.";
                if (d.Loi == null && giaTxt != "" && (!DocSo(giaTxt, out gia) || gia < 0))
                    d.Loi = "Giá nhập tham khảo phải là số >= 0.";
                if (d.Loi != null) continue;

                d.YeuCau = new NguyenLieuRequest
                {
                    TenNguyenLieu = ten,
                    DonViTinh = dvt,
                    TonToiThieu = ton,
                    GiaNhapGanNhat = (double)gia,
                    TrangThai = "Active"
                };
            }
        }

        private async Task KiemTraMonAnAsync(List<DongPhanTich> dong)
        {
            var loaiMons = await _loaiMon.DanhSachQuanTriAsync();
            var nguyenLieus = await _nguyenLieu.DanhSachAsync(null);
            var daCo = new HashSet<string>((await _monAn.DanhSachAsync()).Select(m => VanBan.ChuanTen(m.TenMon)));
            var trongFile = new HashSet<string>();

            foreach (var d in dong)
            {
                string ten = d.GiaTri[0], loaiTxt = d.GiaTri[1], giaTxt = d.GiaTri[2], moTa = d.GiaTri[3], dlTxt = d.GiaTri[4];
                d.Loi = BatBuoc(ten, "Tên món", 150)
                        ?? BatBuoc(loaiTxt, "Loại món", 200)
                        ?? BatBuoc(giaTxt, "Đơn giá", 50)
                        ?? BatBuoc(dlTxt, "Định lượng", 4000)
                        ?? QuaDai(moTa, "Mô tả", 2000)
                        ?? TrungTen(ten, daCo, trongFile, "Món");
                if (d.Loi != null) continue;

                var loai = loaiMons.FirstOrDefault(x => VanBan.ChuanTen(x.TenLoaiMon) == VanBan.ChuanTen(loaiTxt))
                           ?? loaiMons.FirstOrDefault(x => string.Equals(x.MaLoaiMon, loaiTxt, StringComparison.OrdinalIgnoreCase));
                if (loai == null) { d.Loi = $"Loại món \"{loaiTxt}\" không tồn tại."; continue; }

                if (!DocSo(giaTxt, out var gia) || gia < 0) { d.Loi = "Đơn giá phải là số >= 0."; continue; }

                var (dinhLuong, loiDl) = DocDinhLuong(dlTxt, nguyenLieus);
                if (loiDl != null) { d.Loi = loiDl; continue; }

                d.YeuCau = new TaoMonAnRequest
                {
                    TenMon = ten,
                    MaLoaiMon = loai.MaLoaiMon!,
                    DonGia = (double)gia,
                    MoTa = string.IsNullOrWhiteSpace(moTa) ? null : moTa,
                    DinhLuong = dinhLuong
                };
            }
        }

        /// <summary>"Thịt bò: 0.15; Bánh phở: 0.2" → danh sách định lượng (tra nguyên liệu theo tên hoặc mã).</summary>
        private static (List<DinhLuongItemRequest>, string?) DocDinhLuong(string txt, List<NguyenLieu> nguyenLieus)
        {
            var ds = new List<DinhLuongItemRequest>();
            var phan = txt.Split(new[] { ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var p in phan)
            {
                int k = Math.Max(p.LastIndexOf(':'), p.LastIndexOf('='));
                if (k <= 0) return (ds, $"Định lượng \"{p}\" sai dạng, cần \"Tên nguyên liệu: số lượng\".");
                var tenNl = p.Substring(0, k).Trim();
                var slTxt = p.Substring(k + 1).Trim();

                var nl = nguyenLieus.FirstOrDefault(n => VanBan.ChuanTen(n.TenNguyenLieu) == VanBan.ChuanTen(tenNl))
                         ?? nguyenLieus.FirstOrDefault(n => string.Equals(n.MaNguyenLieu, tenNl, StringComparison.OrdinalIgnoreCase));
                if (nl == null) return (ds, $"Nguyên liệu \"{tenNl}\" không tồn tại.");
                if (!DocSo(slTxt, out var sl) || sl <= 0) return (ds, $"Số lượng của \"{tenNl}\" phải là số > 0.");
                if (ds.Any(x => x.MaNguyenLieu == nl.MaNguyenLieu)) return (ds, $"Nguyên liệu \"{tenNl}\" bị lặp trong định lượng.");
                ds.Add(new DinhLuongItemRequest { MaNguyenLieu = nl.MaNguyenLieu, SoLuongCan = sl });
            }
            if (ds.Count == 0) return (ds, "Món phải có ít nhất 1 nguyên liệu trong định lượng.");
            return (ds, null);
        }

        private async Task KiemTraNhaCungCapAsync(List<DongPhanTich> dong)
        {
            var daCo = new HashSet<string>((await _nhaCungCap.DanhSachAsync(null)).Select(n => VanBan.ChuanTen(n.TenNhaCungCap)));
            var trongFile = new HashSet<string>();
            foreach (var d in dong)
            {
                string ten = d.GiaTri[0], sdt = d.GiaTri[1].Replace(" ", "").Replace(".", ""), diaChi = d.GiaTri[2], email = d.GiaTri[3];
                d.Loi = BatBuoc(ten, "Tên nhà cung cấp", 150)
                        ?? QuaDai(diaChi, "Địa chỉ", 255)
                        ?? QuaDai(email, "Email", 100)
                        ?? TrungTen(ten, daCo, trongFile, "Nhà cung cấp");
                if (d.Loi == null && sdt != "" && !KhachHangValidator.SoDienThoaiRegex.IsMatch(sdt))
                    d.Loi = "Số điện thoại phải gồm 10 số, bắt đầu bằng 0.";
                if (d.Loi == null && email != "" && !KhachHangValidator.EmailRegex.IsMatch(email))
                    d.Loi = "Email không hợp lệ.";
                if (d.Loi != null) continue;

                d.YeuCau = new NhaCungCap
                {
                    TenNhaCungCap = ten,
                    SoDienThoai = sdt == "" ? null : sdt,
                    DiaChi = diaChi == "" ? null : diaChi,
                    Email = email == "" ? null : email,
                    TrangThai = "Active"
                };
            }
        }

        // ── Tiện ích kiểm tra ───────────────────────────────────────────────────────

        private static string? BatBuoc(string v, string ten, int toiDa) =>
            string.IsNullOrWhiteSpace(v) ? $"Thiếu {ten.ToLowerInvariant()}." : QuaDai(v, ten, toiDa);

        private static string? QuaDai(string v, string ten, int toiDa) =>
            v.Length > toiDa ? $"{ten} dài quá {toiDa} ký tự." : null;

        /// <summary>Trùng tên với dữ liệu đã có hoặc với dòng phía trên trong file.</summary>
        private static string? TrungTen(string ten, HashSet<string> daCo, HashSet<string> trongFile, string nhan)
        {
            var k = VanBan.ChuanTen(ten);
            if (daCo.Contains(k)) return $"{nhan} \"{ten}\" đã có trong hệ thống.";
            if (!trongFile.Add(k)) return $"{nhan} \"{ten}\" bị lặp trong file.";
            return null;
        }

        private static readonly Regex NhomNghinCham = new(@"^\d{1,3}(\.\d{3})+$");
        private static readonly Regex NhomNghinPhay = new(@"^\d{1,3}(,\d{3})+$");

        /// <summary>
        /// Đọc số từ ô Excel: ô số đến dạng invariant ("1234.5"); ô chữ chấp nhận "250.000", "250,000", "1,5", "55000đ".
        /// </summary>
        public static bool DocSo(string? s, out decimal so)
        {
            so = 0;
            if (string.IsNullOrWhiteSpace(s)) return false;
            var t = s.Trim().Replace(" ", "").Replace(" ", "").TrimEnd('đ', 'Đ', 'd', 'D');
            if (NhomNghinCham.IsMatch(t)) t = t.Replace(".", "");
            else if (NhomNghinPhay.IsMatch(t)) t = t.Replace(",", "");
            else if (t.Contains(',') && !t.Contains('.')) t = t.Replace(',', '.');
            return decimal.TryParse(t, NumberStyles.Number | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out so);
        }
    }
}
