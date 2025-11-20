using Microsoft.Identity.Client;
using MVC_Project.DTO;
using MVC_Project.Factory;
using MVC_Project.Repositories;
using System.Reflection.Metadata.Ecma335;

namespace MVC_Project.Services
{
    public class DepartmentService(IDepartmentRepository departmentRepository,IUnitOfWork unitOfWork ) : IDepartmentService
    {
        private readonly IDepartmentRepository departmentRepository = departmentRepository;
        private readonly IUnitOfWork unitOfWork1 = unitOfWork;

        //GetAllDepartmentsDto
        public IEnumerable<DepartmentDto> GetAllDepartments()
        {
            var department = unitOfWork.DepartmentRepository.GetAll();
            return department.Select(D => D.ToDepartmentDto());
        }
        public DepartmentDetailsDto? GetById(int id)
        {
            var Department = unitOfWork.DepartmentRepository.GetById(id);
            if (Department == null)
            {
                return null;
            }
            else
            {
                return Department.GetByDepartmentId() ?? null;
            }
        }
        public int AddDepartment(CreateDepartmentDto dto)
        {
            var add = unitOfWork.DepartmentRepository.Add(new Department
            {
                Name = dto.Name,
                Code = dto.Code,
                DateofCreation = dto.DateofCreation,
                Description = dto.Description
            });
            return add;
        }
        public int UpdateDepartment(UpdatedDepartmentDto dto)
        {
            var update =unitOfWork1.DepartmentRepository.Update(new Department
            {
                Name = dto.Name,
                Code = dto.Code,
                DateofCreation = dto.DateofCreation,
                Description = dto.Description,
            });
            return update;

        }
        public bool DeleteDepartment(int id)
        {
            var department = unitOfWork1.DepartmentRepository.GetById(id);
            if (department == null)
            {
                return false;
            }

            int result =unitOfWork1.DepartmentRepository.Delete(department);

            return result > 0;
        }


    }
}


    

