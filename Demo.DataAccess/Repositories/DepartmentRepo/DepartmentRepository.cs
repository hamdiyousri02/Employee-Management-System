using Demo.DataAccess.Data.Contexts;
using Demo.DataAccess.Models.DepartmentModel;

namespace Demo.DataAccess.Repositories.DepartmentRepo
{
    public class DepartmentRepository(ApplicationDbContext _dbContext) : GenericRepository<Department>(_dbContext), IDepartmentRepository
    {
    }
}