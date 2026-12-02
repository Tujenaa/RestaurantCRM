using RestaurantCRM.BusinessLogic.Abstractions.Repositories;

namespace RestaurantCRM.BusinessLogic.Helpers
{
    public static class CodeGenerator
    {
        public static string RemoveVietnameseAccents(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            string[] vietnameseSigns = new string[]
            {
                "aAeEoOuUiIdDyY",
                "áàạảãâấầậẩẫăắằặẳẵ",
                "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
                "éèẹẻẽêếềệểễ",
                "ÉÈẸẺẼÊẾỀỆỂỄ",
                "óòọỏõôốồộổỗơớờợởỡ",
                "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",
                "úùụủũưứừựửữ",
                "ÚÙỤỦŨƯỨỪỰỬỮ",
                "íìịỉĩ",
                "ÍÌỊỈĨ",
                "đ",
                "Đ",
                "ýỳỵỷỹ",
                "ÝỲỴỶỸ"
            };
            for (int i = 1; i < vietnameseSigns.Length; i++)
            {
                for (int j = 0; j < vietnameseSigns[i].Length; j++)
                    text = text.Replace(vietnameseSigns[i][j], vietnameseSigns[0][i - 1]);
            }
            return text;
        }

        public static async Task<string> GenerateMaLoaiMonAsync(IMaChungTuRepository repo)
        {
            const string prefix = "LM";
            await repo.KhoaSinhMaAsync($"CodeGen:{prefix}");
            var codes = await repo.LayMaLoaiMonAsync();

            int maxNum = 0;
            foreach (var code in codes)
            {
                var numStr = code.Substring(prefix.Length);
                if (int.TryParse(numStr, out int val) && val > maxNum)
                {
                    maxNum = val;
                }
            }

            int nextNum = maxNum + 1;
            while (await repo.TonTaiMaLoaiMonAsync(nextNum))
            {
                nextNum++;
            }
            return $"{prefix}{nextNum:D3}";
        }

        public static async Task<string> GenerateMaMonAnAsync(IMaChungTuRepository repo)
        {
            const string prefix = "MA";
            await repo.KhoaSinhMaAsync($"CodeGen:{prefix}");
            var codes = await repo.LayMaMonAnAsync();

            int maxNum = 0;
            foreach (var code in codes)
            {
                var numStr = code.Substring(prefix.Length);
                if (int.TryParse(numStr, out int val) && val > maxNum)
                {
                    maxNum = val;
                }
            }

            int nextNum = maxNum + 1;
            while (await repo.TonTaiMaMonAnAsync(nextNum))
            {
                nextNum++;
            }
            return $"{prefix}{nextNum:D3}";
        }

        public static async Task<string> GenerateMaNhaCungCapAsync(IMaChungTuRepository repo)
        {
            await repo.KhoaSinhMaAsync("CodeGen:NCC");
            var codes = await repo.LayMaNhaCungCapAsync();

            int maxNum = 0;
            foreach (var code in codes)
            {
                var numStr = code.Substring(3);
                if (int.TryParse(numStr, out int val) && val > maxNum)
                {
                    maxNum = val;
                }
            }

            int nextNum = maxNum + 1;
            while (await repo.TonTaiMaNhaCungCapAsync(nextNum))
            {
                nextNum++;
            }
            return $"NCC{nextNum:D3}";
        }

        public static async Task<string> GenerateMaNguyenLieuAsync(IMaChungTuRepository repo)
        {
            await repo.KhoaSinhMaAsync("CodeGen:NL");
            var codes = await repo.LayMaNguyenLieuAsync();

            int maxNum = 0;
            foreach (var code in codes)
            {
                var numStr = code.Substring(2);
                if (int.TryParse(numStr, out int val) && val > maxNum)
                {
                    maxNum = val;
                }
            }

            int nextNum = maxNum + 1;
            while (await repo.TonTaiMaNguyenLieuAsync(nextNum))
            {
                nextNum++;
            }
            return $"NL{nextNum:D2}";
        }

        public static async Task<string> GenerateMaDinhLuongAsync(IMaChungTuRepository repo)
        {
            await repo.KhoaSinhMaAsync("CodeGen:DL");
            var codes = await repo.LayMaDinhLuongAsync();

            int maxNum = 0;
            foreach (var code in codes)
            {
                var numStr = code.Substring(2);
                if (int.TryParse(numStr, out int val) && val > maxNum)
                {
                    maxNum = val;
                }
            }

            int nextNum = maxNum + 1;
            while (await repo.TonTaiMaDinhLuongAsync(nextNum))
            {
                nextNum++;
            }
            return $"DL{nextNum:D2}";
        }

        public static async Task<string> GenerateMaPhieuNhapAsync(IMaChungTuRepository repo)
        {
            string prefix = $"PN{DateTime.Now:yyMMdd}-";
            await repo.KhoaSinhMaAsync($"CodeGen:{prefix}");
            var codes = await repo.LayMaPhieuNhapAsync(prefix);

            int maxNum = 0;
            foreach (var code in codes)
            {
                var numStr = code.Substring(prefix.Length);
                if (int.TryParse(numStr, out int val) && val > maxNum)
                {
                    maxNum = val;
                }
            }

            int nextNum = maxNum + 1;
            while (await repo.TonTaiMaPhieuNhapAsync(prefix, nextNum))
            {
                nextNum++;
            }
            return $"{prefix}{nextNum:D3}";
        }

        /// <summary>
        /// Sinh mã khách hàng tiếp theo dạng KH001, KH002, ... Dùng chung cho đăng ký (Web) và thêm khách (quản trị).
        /// Chỉ tính các mã có phần số tối đa 5 chữ số để bỏ qua mã cũ sinh theo thời gian (vd. KH834512).
        /// </summary>
        public static async Task<string> GenerateMaKhachHangAsync(IMaChungTuRepository repo)
        {
            const string prefix = "KH";
            await repo.KhoaSinhMaAsync($"CodeGen:{prefix}");
            var codes = await repo.LayMaKhachHangAsync();

            int maxNum = 0;
            foreach (var code in codes)
            {
                var numStr = code.Substring(prefix.Length);
                if (numStr.Length is >= 1 and <= 5 && int.TryParse(numStr, out int val) && val > maxNum)
                {
                    maxNum = val;
                }
            }

            int nextNum = maxNum + 1;
            while (await repo.TonTaiMaKhachHangAsync(nextNum))
            {
                nextNum++;
            }
            return $"{prefix}{nextNum:D3}";
        }

        public static async Task<string> GenerateMaHoaDonAsync(IMaChungTuRepository repo)
        {
            string prefix = $"HD{DateTime.Now:yyMMdd}-";
            await repo.KhoaSinhMaAsync($"CodeGen:{prefix}");
            var codes = await repo.LayMaHoaDonAsync(prefix);

            int maxNum = 0;
            foreach (var code in codes)
            {
                var numStr = code.Substring(prefix.Length);
                if (int.TryParse(numStr, out int val) && val > maxNum)
                {
                    maxNum = val;
                }
            }

            int nextNum = maxNum + 1;
            while (await repo.TonTaiMaHoaDonAsync(prefix, nextNum))
            {
                nextNum++;
            }
            return $"{prefix}{nextNum:D3}";
        }
    }
}
