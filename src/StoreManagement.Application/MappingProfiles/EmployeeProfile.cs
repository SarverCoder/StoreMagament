using AutoMapper;
using StoreManagement.Application.Models.Employees;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<Employee, EmployeeDto>().ReverseMap();
        CreateMap<UpdateEmployeeDto, Employee>();
    }
}