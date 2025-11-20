using AutoMapper;
using Microsoft.CodeAnalysis;
using MVC_Project.DTO;

namespace MVC_Project
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeDto>();
            CreateMap<Employee, EmployeeDetailsDto>()
                .ForMember(dest=>dest.EmpGender,options=>options.MapFrom(src=>src.Gender))
                .ForMember(dest=>dest.EmpType,options=>options.MapFrom(src=>src.employeeType));
            CreateMap<CreatedEmployeeDto, Employee>();
            CreateMap<UpdateEmployeeDto, Employee>();
        }
    }
}
