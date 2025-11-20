using MVC_Project.DTO;

namespace MVC_Project.Services
{
    public interface IEmployeeService
    {
        int AddEmployee(CreatedEmployeeDto createdEmployeeDto);
        IEnumerable<EmployeeDto> GetAll();
        EmployeeDetailsDto? GetById(int id);
        int Update(UpdateEmployeeDto updateEmployeeDto);
    }
}