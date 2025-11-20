using AutoMapper;
using MVC_Project.DTO;
using MVC_Project.Repositories;
using MVC_Project.Services;

namespace MVC_Project
{
    public class EmpService(IEmployeeRepository employeeRepository,IMapper mapper) : IEmployeeService
    {
        private readonly IEmployeeRepository employeeRepository = employeeRepository;
        private readonly IMapper mapper = mapper;

        public int AddEmployee(CreatedEmployeeDto createdEmployeeDto)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<EmployeeDto> GetAll()
        {
            var emps = employeeRepository.GetAllEmployees();
            var employeeDto = mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(emps);
            return employeeDto;
        }

        public EmployeeDetailsDto? GetById(int id)
        {
            throw new NotImplementedException();
        }

        public int Update(UpdateEmployeeDto updateEmployeeDto)
        {
            throw new NotImplementedException();
        }
    }
}
