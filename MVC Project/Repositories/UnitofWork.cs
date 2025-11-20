
namespace MVC_Project.Repositories
{
    public class UnitOfWork(
        IEmployeeRepository employeeRepository,
        IDepartmentRepository departmentRepository,
        MyContext myContext
    ) : IUnitOfWork
    {
        public IEmployeeRepository EmployeeRepository => employeeRepository;

        public IDepartmentRepository DepartmentRepository => departmentRepository;

        public int SaveChanges()
        {
            throw new NotImplementedException();
        }
    }
}
