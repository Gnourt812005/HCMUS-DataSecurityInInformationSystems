using oracle_winform.Models;

namespace oracle_winform.Services.PersonalInfo
{
    public interface IPersonalInfoService
    {
        Task<PersonalInfoModel?> GetPatientPersonalInfoAsync();
        Task<PersonalInfoModel?> GetEmployeePersonalInfoAsync();
        Task UpdatePatientPersonalInfoAsync(PersonalInfoModel patient);
        Task UpdateEmployeePersonalInfoAsync(PersonalInfoModel employee);
    }
}
