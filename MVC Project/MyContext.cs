using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.General;
using MVC_Project.Configurations;

namespace MVC_Project
{
    public class MyContext: IdentityDbContext<ApplicationUser>
    {
        public MyContext(DbContextOptions<MyContext> dbContext) : base(dbContext)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyContext).Assembly);
            modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
            //
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyContext).Assembly);
            modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
          
        }
      
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
    }
}
