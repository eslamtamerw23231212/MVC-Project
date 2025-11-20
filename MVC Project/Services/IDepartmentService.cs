using MVC_Project.DTO;

namespace MVC_Project.Services
{
    public interface IDepartmentService
    {
        int AddDepartment(CreateDepartmentDto dto);
        bool DeleteDepartment(int id);
        IEnumerable<DepartmentDto> GetAllDepartments();
        DepartmentDetailsDto? GetById(int id);
        int UpdateDepartment(UpdatedDepartmentDto dto);
    }
}