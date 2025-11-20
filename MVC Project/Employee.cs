using System.ComponentModel.DataAnnotations;

namespace MVC_Project
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }
        public decimal Salary { get; set; }
        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        public string Email { get; set; }
        [Phone]
        public int PhoneNumber { get; set; }
        public DateTime HiringDate { get; set; }
        public string Gender { get; set; }
        public string employeeType { get; set; }
        public string? ImageName { get; set; }
    }
}
