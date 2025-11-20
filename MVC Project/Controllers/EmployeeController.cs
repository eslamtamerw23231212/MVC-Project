using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using MVC_Project.DTO;
using MVC_Project.Interface;
using MVC_Project.Services;

namespace MVC_Project.Controllers
{
    public class EmployeeController(MyContext myContext,IEmployeeService employeeService,IAttachementService attachementService) : Controller
    {
        private readonly MyContext myContext = myContext;
        private readonly IEmployeeService employeeService = employeeService;
        private readonly IAttachementService attachementService = attachementService;

        public IActionResult Index(string? EmployeeSearchName)
        {
            var employee = employeeService.GetAll();
            if (!string.IsNullOrWhiteSpace(EmployeeSearchName))
            {
                employee = employee.Where(E => E.Name.Contains(EmployeeSearchName)).ToList();
            }
            return View(employee);
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var employee = myContext.Employees.Find(id);
            if (employee == null)
            {
                return NotFound();
            }
            var employeeDto = new EmployeeDetailsDto()
            {
                Name=employee.Name,
                Age = employee.Age,
                Email = employee.Email,
                Address = employee.Address,
                PhoneNumber = employee.PhoneNumber.ToString(),
                HiringDate = employee.HiringDate,
                Salary = employee.Salary,
                EmpGender = employee.Gender,
                EmpType = employee.employeeType,

            };
           if(employeeDto.Image is not null)
            {
                employee.ImageName = attachementService.Upload(employeeDto.Image, "Images");
            }
            return View(employeeDto);
           
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(Employee employee)
        {
            myContext.Employees.Add(employee);
            myContext.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = myContext.Employees.Find(id);
            var employee1 = new UpdateEmployeeDto() { 
                Name=employee.Name,
                Age=employee.Age,
                Email=employee.Email,
                PhoneNumber=employee.PhoneNumber.ToString(),
                Address=employee.Address,
                HiringDate=employee.HiringDate,
                Salary=employee.Salary,
                Gender=employee.Gender,
                EmployeeType=employee.employeeType,
                IsActive=employee.IsActive,

            };
            return View(employee1);

        }

        [HttpPost]
        public IActionResult Edit(Employee employee)
        {
            myContext.Employees.Update(employee);
            myContext.SaveChanges();
            return RedirectToAction("Index");

            }
        
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var delete = myContext.Employees.Find(id);
            return View(delete);
        }
        [HttpPost]
        public IActionResult Delete(Employee employee)
        {
            myContext.Employees.Remove(employee);
            myContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
