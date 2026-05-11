using Demo.DataAccess.Repositories.DepartmentRepo;
using Demo.DataAccess.Repositories.EmployeeRepo;

namespace Demo.DataAccess.Repositories.UnitOfWork
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        IEmployeeRepository employeeRepository { get; }
        IDepartmentRepository departmentRepository { get; }

        Task<int> SaveChangesAsync();
    }
}