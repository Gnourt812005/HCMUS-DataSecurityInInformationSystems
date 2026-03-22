using CommunityToolkit.Mvvm.ComponentModel;
using oracle_winform.Services.Patient;
using System.Collections.ObjectModel;

namespace oracle_winform.ViewModels.Patient
{
    public partial class PatientListViewModel : BaseViewModel
    {
        private readonly IPatientService _patientService;

        [ObservableProperty]
        private ObservableCollection<PatientListItemViewModel> patients = new();

        [ObservableProperty]
        private PatientListItemViewModel? selectedPatient;

        [ObservableProperty]
        private int currentPage = 1;

        [ObservableProperty]
        private int totalPages = 1;

        [ObservableProperty]
        private int pageSize = 20;

        [ObservableProperty]
        private int totalItems = 0;

        public event EventHandler<string>? ErrorOccurred;

        public PatientListViewModel(IPatientService patientService)
        {
            _patientService = patientService;
            Title = "Danh sách b?nh nhân";
        }

        public async Task LoadPatientsAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                var pageData = await _patientService.GetPatientsAsync(CurrentPage, PageSize);

                Patients.Clear();
                foreach (var item in pageData.Items)
                {
                    Patients.Add(new PatientListItemViewModel
                    {
                        MaBn = item.MaBn,
                        TenBn = item.TenBn,
                        Phai = item.Phai,
                        NgaySinh = item.NgaySinh,
                        Cccd = item.Cccd
                    });
                }

                TotalItems = pageData.Pagination.TotalItems;
                TotalPages = pageData.Pagination.TotalPages;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Failed to load patients: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task NextPageAsync()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                await LoadPatientsAsync();
            }
        }

        public async Task PreviousPageAsync()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                await LoadPatientsAsync();
            }
        }

        public Task CreatePatientAsync(string tenBn, string phai, DateTime ngaySinh, string cccd)
        {
            ErrorOccurred?.Invoke(this, "Create patient API is not implemented yet in real service.");
            return Task.CompletedTask;
        }
    }

    public class PatientListItemViewModel
    {
        public int MaBn { get; set; }
        public string TenBn { get; set; } = string.Empty;
        public string Phai { get; set; } = string.Empty;
        public DateTime NgaySinh { get; set; }
        public string Cccd { get; set; } = string.Empty;
    }
}
