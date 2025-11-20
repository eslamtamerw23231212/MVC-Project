
namespace MVC_Project.Repositories
{
    public interface IDepartmentRepository
    {
        MyContext MyContext { get; }

        int Add(Department department);
        int Delete(Department department);
        IEnumerable<Department> GetAll(bool withTracking = false);
        Department? GetById(int id);
        int Update(Department department);
    }
}