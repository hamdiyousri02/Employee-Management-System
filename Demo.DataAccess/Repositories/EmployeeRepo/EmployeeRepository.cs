using Demo.DataAccess.Data.Contexts;

namespace Demo.DataAccess.Repositories.EmployeeRepo
{
    public class EmployeeRepository(ApplicationDbContext _dbContext) : GenericRepository<Employee>(_dbContext), IEmployeeRepository
    {
    }
}