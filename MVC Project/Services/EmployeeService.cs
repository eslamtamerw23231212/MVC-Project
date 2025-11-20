using AutoMapper;
using MVC_Project.DTO;
using MVC_Project.Factory;
using MVC_Project.Repositories;

namespace MVC_Project.Services
{
    public class EmployeeService(IEmployeeRepository employeeRepository, MyContext myContext,IMapper mapper,IUnitOfWork unitOfWork) : IEmployeeService
    {
        private readonly IEmployeeRepository employeeRepository = employeeRepository;
        private readonly MyContext myContext = myContext;
        private readonly IMapper mapper = mapper;
        private readonly IUnitOfWork unitOfWork = unitOfWork;
        

        //GetAllEmployees
        public IEnumerable<EmployeeDto> GetAll()
        {
            var employee =unitOfWork.EmployeeRepository.GetAllEmployees();
            var employeeDto = mapper.Map<IEnumerable<Employee>, IEnumerable<EmployeeDto>>(employee);
            return employeeDto;
        }
        //Get EmployeeBy Id
        public EmployeeDetailsDto? GetById(int id)
        {
            var employee = unitOfWork.EmployeeRepository.GetEmployeeById(id);
            if (employee == null)
            {
                return null;
            }
            else
            {
              return  mapper.Map<Employee, EmployeeDetailsDto>(employee);
            }
           
        }
        //Add Employee
        public int AddEmployee(CreatedEmployeeDto createdEmployeeDto)
        {
            var Employee = mapper.Map<CreatedEmployeeDto, Employee>(createdEmployeeDto);
            return unitOfWork.EmployeeRepository.Add(Employee);

        }
        //Update Employee
        public int Update(UpdateEmployeeDto updateEmployeeDto)
        {
            var update = mapper.Map<UpdateEmployeeDto, Employee>(updateEmployeeDto);
            return unitOfWork.EmployeeRepository.Update(update);
        }
    }
}
