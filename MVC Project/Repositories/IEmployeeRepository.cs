
namespace MVC_Project.Repositories
{
    public interface IEmployeeRepository
    {
        int Add(Employee employee);
        int Delete(Employee employee);
        IEnumerable<Employee> GetAllEmployees(bool withTracking = false);
        Employee? GetEmployeeById(int id);
        int Update(Employee employee);
    }
}