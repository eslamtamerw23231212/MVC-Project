using MVC_Project.DTO;

namespace MVC_Project.Factory
{
    public static class EmployeeFactory
    {
        public static EmployeeDetailsDto GetByDetails(Employee employee)
        {
            return new EmployeeDetailsDto()
            {
                Id = employee.Id,
                Name = employee.Name,
                Age = employee.Age,
                Address = employee.Address,
                Salary = employee.Salary,
                Email = employee.Email,
                PhoneNumber = employee.PhoneNumber.ToString(),
                HiringDate = employee.HiringDate,
            };

        }
        public static CreatedEmployeeDto Create(EmployeeDto employeeDto)
        {
            return new CreatedEmployeeDto()
            {
                Name = employeeDto.Name,
                Age = employeeDto.Age,
                Salary = employeeDto.Salary,
                Email = employeeDto.Email,
                Gender = employeeDto.Gender,
                EmployeeType = employeeDto.EmployeeType,
            };

        }
        public static UpdateEmployeeDto Update(EmployeeDto updateEmployeeDto)
        {
            return new UpdateEmployeeDto()
            {
                Name = updateEmployeeDto.Name,
                Id = updateEmployeeDto.Id,
                Salary = updateEmployeeDto.Salary,

            };
        }
    }
}
