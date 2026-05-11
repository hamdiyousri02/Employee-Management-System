using Demo.BusinessLogic.DataTransferObjects.DepartmentDtos;

namespace Demo.BusinessLogic.Services.DepartmentServices
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentDto>> GetAllAsync();

        Task<DepartmentDetailsDto?> GetDepartmentByIdAsync(int id);

        Task<int> AddDepartmentAsync(CreatedDepartmentDto departmentDto);

        Task<int> UpdateDepartmentAsync(UpdatedDepartmentDto departmentDto);

        Task<bool> DeleteDepartmentAsync(int id);
    }
}