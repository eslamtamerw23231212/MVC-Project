using Microsoft.EntityFrameworkCore;

namespace MVC_Project.Repositories
{
    public class EmployeeRepository(MyContext myContext) : IEmployeeRepository
    {
        private readonly MyContext myContext = myContext;
        //GetAllEmployees
        public IEnumerable<Employee> GetAllEmployees(bool withTracking = false)
        {
            if (withTracking)
            {
                myContext.Employees.ToList();
            }
            else
            {
                myContext.Employees.AsNoTracking().ToList();
            }
            return myContext.Employees;
        }
        //Get Employee By Id
        public Employee? GetEmployeeById(int id)
        {
            var employee = myContext.Employees.Find(id);
            return employee;
        }
        //Add
        public int Add(Employee employee)
        {
            var add = myContext.Employees.Add(employee);
            return myContext.SaveChanges();
        }
        public int Update(Employee employee)
        {
            var update = myContext.Employees.Update(employee);
            return myContext.SaveChanges();
        }
        public int Delete(Employee employee)
        {
            var delete = myContext.Employees.Remove(employee);
            return myContext.SaveChanges();
        }
    }
}
