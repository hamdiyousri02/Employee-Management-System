using AutoMapper;
using Demo.BusinessLogic.DataTransferObjects.EmployeeDtos;
using Demo.DataAccess.Models.EmployeeModel;
using Demo.DataAccess.Repositories.UnitOfWork;

namespace Demo.BusinessLogic.Services.EmployeeServices
{
    public class EmployeeService(IUnitOfWork _unitOfWork, IMapper _mapper) : IEmployeeService
    {
        public async Task<IEnumerable<EmployeeDto>> GetAllEmployeeAsync(string? EmployeeSearchName)
        {
            IEnumerable<Employee> employees;
            if (string.IsNullOrEmpty(EmployeeSearchName))
                employees = await _unitOfWork.employeeRepository.GetAllAsync();
            else
                employees = _unitOfWork.employeeRepository.GetAll(e => e.Name.ToLower().Contains(EmployeeSearchName.ToLower()));

            var employeeDtos = _mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(employees);
            return employeeDtos;
        }

        public async Task<EmployeeDetailsDto?> GetEmployeeByIdAsync(int id)
        {
            var emp = await _unitOfWork.employeeRepository.GetByIdAsync(id);
            return emp is null ? null : _mapper.Map<Employee, EmployeeDetailsDto>(emp);
        }

        public async Task<int> CreateEmployeeAsync(CreatedEmployeeDto createdEmployeeDto)
        {
            var employee = _mapper.Map<Employee>(createdEmployeeDto);
            employee.ImageName = createdEmployeeDto.ImagePath;

            _unitOfWork.employeeRepository.Add(employee);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> UpdatedEmployeeAsync(UpdatedEmployeeDto updatedEmployeeDto)
        {
            var employee = await _unitOfWork.employeeRepository.GetByIdAsync(updatedEmployeeDto.Id);

            if (employee == null)
                return 0;

            employee.Name = updatedEmployeeDto.Name;
            employee.Age = updatedEmployeeDto.Age ?? employee.Age;
            employee.Address = updatedEmployeeDto.Address;
            employee.Salary = updatedEmployeeDto.Salary;
            employee.IsActive = updatedEmployeeDto.IsActive;
            employee.Email = updatedEmployeeDto.Email;
            employee.PhoneNumber = updatedEmployeeDto.PhoneNumber;
            employee.HiringDate = updatedEmployeeDto.HiringDate.ToDateTime(TimeOnly.MinValue);
            employee.Gender = updatedEmployeeDto.Gender;
            employee.EmployeeType = updatedEmployeeDto.EmployeeType;
            employee.DepartmentId = updatedEmployeeDto.DepartmentId;
            employee.ImageName = updatedEmployeeDto.ImagePath;

            _unitOfWork.employeeRepository.Update(employee);
            return await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _unitOfWork.employeeRepository.GetByIdAsync(id);
            if (employee is null) return false;
            else
            {
                employee.IsDeleted = true;
                _unitOfWork.employeeRepository.Update(employee);
                return await _unitOfWork.SaveChangesAsync() > 0 ? true : false;
            }
        }
    }
}