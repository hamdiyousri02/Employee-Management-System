using Demo.BusinessLogic.DataTransferObjects.DepartmentDtos;
using Demo.BusinessLogic.Factories;
using Demo.DataAccess.Repositories.UnitOfWork;

namespace Demo.BusinessLogic.Services.DepartmentServices
{
    public class DepartmentService(IUnitOfWork _unitOfWork) : IDepartmentService
    {
        public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
        {
            var departments = await _unitOfWork.departmentRepository.GetAllAsync();
            return departments.Select(D => D.ToDepartmentDto());
        }

        public async Task<DepartmentDetailsDto?> GetDepartmentByIdAsync(int id)
        {
            var department = await _unitOfWork.departmentRepository.GetByIdAsync(id);
            return department is null ? null : department.ToDepartmentDetailsDto();
        }

        public Task<int> AddDepartmentAsync(CreatedDepartmentDto departmentDto)
        {
            var department = departmentDto.ToEntity();
            _unitOfWork.departmentRepository.Add(department);
            return _unitOfWork.SaveChangesAsync();
        }

        public Task<int> UpdateDepartmentAsync(UpdatedDepartmentDto departmentDto)
        {
            _unitOfWork.departmentRepository.Update(departmentDto.ToEntity());
            return _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            var department = await _unitOfWork.departmentRepository.GetByIdAsync(id);
            if (department is null)
                return false;
            else
            {
                _unitOfWork.departmentRepository.Remove(department);
                return await _unitOfWork.SaveChangesAsync() > 0 ? true : false;
            }
        }
    }
}