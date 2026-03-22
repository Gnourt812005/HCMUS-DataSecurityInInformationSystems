using oracle_winform.Types;

namespace oracle_winform.Services.Patient
{
    public class MockPatientService
    {
        private readonly List<PatientMockModel> _patients = [];

        public MockPatientService()
        {
            SeedMockData();
        }

        public Task<(List<PatientMockModel> Patients, PaginationInfo Pagination)> GetPatientsAsync(int page = 1, int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;

            var ordered = _patients.OrderBy(x => x.MaBn).ToList();
            var totalItems = ordered.Count;
            var offset = (page - 1) * pageSize;

            var items = ordered
                .Skip(offset)
                .Take(pageSize)
                .ToList();

            var pagination = new PaginationInfo
            {
                CurrentPage = page,
                PageSize = pageSize,
                TotalItems = totalItems
            };

            return Task.FromResult((items, pagination));
        }

        public async Task<List<PatientMockModel>> GetPatientsAsync()
        {
            var (patients, _) = await GetPatientsAsync(1, _patients.Count == 0 ? 20 : _patients.Count);
            return patients;
        }

        public Task<PatientMockModel?> GetPatientByIdAsync(int maBn)
        {
            var patient = _patients.FirstOrDefault(x => x.MaBn == maBn);
            return Task.FromResult(patient);
        }

        public Task<PatientMockModel> CreatePatientAsync(string tenBn, string phai, DateTime ngaySinh, string cccd)
        {
            var nextId = _patients.Count == 0 ? 1 : _patients.Max(x => x.MaBn) + 1;
            var patient = new PatientMockModel
            {
                MaBn = nextId,
                TenBn = tenBn,
                Phai = phai,
                NgaySinh = ngaySinh,
                Cccd = cccd
            };

            _patients.Add(patient);
            return Task.FromResult(patient);
        }

        private void SeedMockData()
        {
            _patients.Clear();

            var ho = new[] { "Nguyen", "Tran", "Le", "Pham", "Hoang", "Vo", "Dang", "Do", "Bui", "Duong" };
            var tenLot = new[] { "Van", "Thi", "Minh", "Quoc", "Thanh", "Ngoc", "Huu", "Anh" };
            var ten = new[] { "An", "Binh", "Chau", "Dung", "Giang", "Huy", "Khanh", "Linh", "Nam", "Phuong", "Trang", "Tuan" };
            var quan = new[] { "Q1", "Q3", "Q5", "Q7", "Q10", "Binh Thanh", "Thu Duc" };

            for (int i = 1; i <= 75; i++)
            {
                var isMale = i % 2 == 1;
                var year = 1970 + (i % 35);
                var month = (i % 12) + 1;
                var day = (i % 27) + 1;

                _patients.Add(new PatientMockModel
                {
                    MaBn = i,
                    TenBn = $"{ho[i % ho.Length]} {tenLot[i % tenLot.Length]} {ten[i % ten.Length]}",
                    Phai = isMale ? "Nam" : "N?",
                    NgaySinh = new DateTime(year, month, day),
                    Cccd = $"0791{i:00000000}",
                    SoNha = (10 + i).ToString(),
                    TenDuong = "Le Loi",
                    QuanHuyen = quan[i % quan.Length],
                    TinhTp = "TP.HCM",
                    TienSuBenh = i % 5 == 0 ? "T?ng huy?t áp" : null,
                    TienSuBenhGd = i % 7 == 0 ? "Ti?u ???ng" : null,
                    DiUngThuoc = i % 9 == 0 ? "Penicillin" : null
                });
            }
        }
    }

    public class PatientMockModel
    {
        public int MaBn { get; set; }
        public string TenBn { get; set; } = string.Empty;
        public string Phai { get; set; } = string.Empty;
        public DateTime NgaySinh { get; set; }
        public string Cccd { get; set; } = string.Empty;
        public string? SoNha { get; set; }
        public string? TenDuong { get; set; }
        public string? QuanHuyen { get; set; }
        public string? TinhTp { get; set; }
        public string? TienSuBenh { get; set; }
        public string? TienSuBenhGd { get; set; }
        public string? DiUngThuoc { get; set; }
    }
}
