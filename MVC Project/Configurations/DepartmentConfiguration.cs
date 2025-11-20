using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MVC_Project.Configurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.Property(D => D.Id);
            builder.Property(D => D.Name).HasColumnType("varchar(10)");
            builder.Property(D => D.Code).HasColumnType("varchar(20)");
            builder.Property(D => D.Description).HasColumnType("varchar(5)");
            builder.Property(D => D.CreatedOn).HasDefaultValueSql("GetDate()");
            builder.Property(D => D.LastModification).HasComputedColumnSql("GetDate()");
        }
    }
}
