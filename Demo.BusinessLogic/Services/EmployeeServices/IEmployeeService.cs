using Demo.BusinessLogic.DataTransferObjects.EmployeeDtos;

namespace Demo.BusinessLogic.Services.EmployeeServices
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDto>> GetAllEmployeeAsync(string? EmployeeSearchName);

        Task<EmployeeDetailsDto?> GetEmployeeByIdAsync(int id);

        Task<int> CreateEmployeeAsync(CreatedEmployeeDto createdEmployeeDto);

        Task<int> UpdatedEmployeeAsync(UpdatedEmployeeDto updatedEmployeeDto);

        Task<bool> DeleteEmployeeAsync(int id);
    }
}