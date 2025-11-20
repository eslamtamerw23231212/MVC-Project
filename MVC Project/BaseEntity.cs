namespace MVC_Project
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public int LastModifiedBy { get; set; }
        public DateTime LastModification { get; set; }
        public bool IsDeleted { get; set; }
    }
}
