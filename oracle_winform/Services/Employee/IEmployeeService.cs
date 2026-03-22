using EmployeeModel = oracle_winform.Models.Employee.Employee;

namespace oracle_winform.Services.Employee
{
    public interface IEmployeeService
    {
        Task<EmployeeModel?> GetEmployeeByIdAsync(int maNv);
        Task UpdateEmployeeInfoAsync(int maNv, string? queQuan, string? soDt);
    }
}
