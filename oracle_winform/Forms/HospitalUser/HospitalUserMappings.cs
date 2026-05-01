namespace oracle_winform.Forms.HospitalUser
{
    public static class HospitalUserMappings
    {
        private static readonly Dictionary<string, string> ChucVuMap = new()
        {
            { "NV", "Nhân Viên" },
            { "GD", "Giám Đốc" },
            { "LD", "Lãnh đạo" }
        };

        private static readonly Dictionary<string, string> MaKhoaMap = new()
        {
            { "TH", "Tiêu hóa" },
            { "TK", "Thần kinh" },
            { "TM", "Tim m?ch" }
        };

        private static readonly Dictionary<string, string> ChiNhanhMap = new()
        {
            { "HCM", "Hồ Chí Minh" },
            { "HN", "Hà Nội" },
            { "HP", "Hải Phòng" }
        };

        public static string GetChucVuDisplay(string? code)
        {
            return string.IsNullOrEmpty(code) ? "" : ChucVuMap.TryGetValue(code, out var display) ? display : code;
        }

        public static string GetMaKhoaDisplay(string? code)
        {
            return string.IsNullOrEmpty(code) ? "" : MaKhoaMap.TryGetValue(code, out var display) ? display : code;
        }

        public static string GetChiNhanhDisplay(string? code)
        {
            return string.IsNullOrEmpty(code) ? "" : ChiNhanhMap.TryGetValue(code, out var display) ? display : code;
        }

        public static List<(string Code, string Display)> GetChucVuOptions()
        {
            return ChucVuMap.Select(x => (x.Key, x.Value)).ToList();
        }

        public static List<(string Code, string Display)> GetMaKhoaOptions()
        {
            return MaKhoaMap.Select(x => (x.Key, x.Value)).ToList();
        }

        public static List<(string Code, string Display)> GetChiNhanhOptions()
        {
            return ChiNhanhMap.Select(x => (x.Key, x.Value)).ToList();
        }
    }
}
