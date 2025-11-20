using Microsoft.AspNetCore.Mvc;
using MVC_Project.Services;
using MVC_Project;

namespace MVC_Project.Controllers
{
    public class DepartmentController(IDepartmentService departmentService,MyContext myContext) : Controller
    {
        private readonly IDepartmentService departmentService = departmentService;
        private readonly MyContext myContext = myContext;

        public IActionResult Index()
        {
            ViewData["Message"] = new Department { Name = "Hello From Index" };
            var departments = departmentService.GetAllDepartments();
            return View(departments);
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Message = "Hello BackEnd";
            return View();
        }
        [HttpPost]
        public IActionResult Create(Department department)
        {
            if (ModelState.IsValid)
            {
                var department1 =myContext.Departments.Add(department);
                myContext.SaveChanges();
                return RedirectToAction("Index");
            }
            ModelState.AddModelError(String.Empty,"Error");
            return View(department);
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            var department = myContext.Departments.Find(id);
            return View(department);
        }
        [HttpGet]
        public IActionResult Edit()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Edit(Department department)
        {
            var dept = myContext.Departments.Update(department);
            myContext.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var dept = myContext.Departments.Find(id);
            return View(dept);
        }
        [HttpPost]
        public IActionResult Delete(Department department)
        {
            var delete = myContext.Departments.Remove(department);
            myContext.SaveChanges();
            return RedirectToAction("Index");

        }
    }
}
