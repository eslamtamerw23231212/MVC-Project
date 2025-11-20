namespace MVC_Project.DTO
{
    public class DepartmentDto
    {
        public int DeptId { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateTime DateofCreation { get; set; }
    }
}
