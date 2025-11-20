using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace MVC_Project.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly MyContext context;

        public DepartmentRepository(MyContext context)
        {
            this.context = context;
        }
        public MyContext MyContext { get; }
        //GetAllDepartments
        public IEnumerable<Department> GetAll(bool withTracking = false)
        {
            if (withTracking)
            {
                context.Departments.ToList();
            }
            else
            {
                context.Departments.AsNoTracking().ToList();
            }
            return context.Departments;
        }
        //Add
        public int Add(Department department)
        {
            context.Departments.Add(department);
            return context.SaveChanges();
        }
        //Update
        public int Update(Department department)
        {
            context.Departments.Update(department);
            return context.SaveChanges();
        }
        //Delete
        public int Delete(Department department)
        {
            context.Departments.Remove(department);
            return context.SaveChanges();
        }
        //GetDepartmentById
        public Department? GetById(int id)
        {
            var department = context.Departments.Find(id);
            return department;
        }
    }
}
