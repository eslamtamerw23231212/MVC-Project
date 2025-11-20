using MVC_Project.DTO;
using MVC_Project.Services;

namespace MVC_Project.Factory
{
    public static class DepartmentFactory
    {
        //GetAll
        public static DepartmentDto ToDepartmentDto(this Department department)
        {
            return new DepartmentDto()
            {
                DeptId = department.Id,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                DateofCreation = department.CreatedOn
            };

        }
        public static DepartmentDetailsDto GetByDepartmentId(this Department D)
        {
            return new DepartmentDetailsDto()
            {
                CreatedBy = D.CreatedBy,
                LastModification = D.LastModification,
                LastModifiedBy = D.LastModifiedBy,
                IsDeleted = D.IsDeleted
            };
        }
        public static Department department1(this UpdatedDepartmentDto dto)
        {
            return new Department()
            {
                Name = dto.Name,
                Code = dto.Code,
                Description = dto.Description,
                DateofCreation = dto.DateofCreation,
            };
        }
        public static CreateDepartmentDto Create(DepartmentDto department)
        {
            return new CreateDepartmentDto()
            {
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                DateofCreation = department.DateofCreation,
            };
        }
        public static UpdatedDepartmentDto Update(DepartmentDto department)
        {
            return new UpdatedDepartmentDto()
            {
                Name = department.Name,
                Code = department.Code,
                Description = department.Description,
                DateofCreation = department.DateofCreation
            };
        }
    }
}
