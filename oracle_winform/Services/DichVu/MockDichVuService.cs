using oracle_winform.Types;

namespace oracle_winform.Services.DichVu
{
    public class MockDichVuService
    {
        private readonly List<DichVuMockModel> _items = [];

        public MockDichVuService()
        {
            Seed();
        }

        public Task<(List<DichVuMockModel> Items, PaginationInfo Pagination)> GetPagedAsync(int page = 1, int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;

            var ordered = _items
                .OrderByDescending(x => x.NgayDv)
                .ThenBy(x => x.MaHsba)
                .ToList();

            var total = ordered.Count;
            var result = ordered.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            var pagination = new PaginationInfo
            {
                CurrentPage = page,
                PageSize = pageSize,
                TotalItems = total
            };

            return Task.FromResult((result, pagination));
        }

        public Task<DichVuMockModel?> GetByKeyAsync(int maHsba, string loaiDv, DateTime ngayDv)
        {
            var item = _items.FirstOrDefault(x =>
                x.MaHsba == maHsba &&
                x.LoaiDv.Equals(loaiDv, StringComparison.OrdinalIgnoreCase) &&
                x.NgayDv.Date == ngayDv.Date);
            return Task.FromResult(item);
        }

        public Task CreateAsync(DichVuMockModel model)
        {
            _items.Add(model);
            return Task.CompletedTask;
        }

        private void Seed()
        {
            var loai = new[] { "Xét nghiệm máu", "Chụp X-Quang", "Siêu âm", "CT Scan", "MRI" };

            for (int i = 1; i <= 40; i++)
            {
                _items.Add(new DichVuMockModel
                {
                    MaHsba = 1000 + (i % 10),
                    LoaiDv = loai[i % loai.Length],
                    NgayDv = DateTime.Today.AddDays(-i),
                    MaKtv = 200 + (i % 15),
                    KetQua = i % 3 == 0 ? "Kết quả bất thường" : "Kết quả bình thường"
                });
            }
        }
    }

    public class DichVuMockModel
    {
        public int MaHsba { get; set; }
        public string LoaiDv { get; set; } = string.Empty;
        public DateTime NgayDv { get; set; }
        public int MaKtv { get; set; }
        public string KetQua { get; set; } = string.Empty;
    }
}
