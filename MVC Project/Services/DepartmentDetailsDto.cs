namespace MVC_Project.Services
{
    public class DepartmentDetailsDto
    {
        public int CreatedBy { get; set; }
        public int LastModifiedBy { get; set; }
        public DateTime LastModification { get; set; }
        public bool IsDeleted { get; set; }
    }
}
