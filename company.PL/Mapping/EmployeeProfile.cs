using AutoMapper;
using company.DAL.Models;
using company.PL.Dtos;

namespace company.PL.Mapping
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile() 
        {
            CreateMap<CreateEmployeeDto, Employee>();
            CreateMap<Employee, CreateEmployeeDto>();
        }

    }
}
