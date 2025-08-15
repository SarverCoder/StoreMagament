using AutoMapper;
using StoreManagement.Application.Models.Customer;
using StoreManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoreManagement.Application.MappingProfiles;

public class CustomerProfile : Profile
{
    public CustomerProfile()
    {
        CreateMap<CustomerCreateDto, Customer>();
        CreateMap<CustomerUpdateDto, Customer>()
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

        // Mapping -> DTO (Status string, TotalPurchase from Orders)
        CreateMap<Customer, CustomerGetDto>()
            .ForMember(d => d.CustomerStatus,
                opt => opt.MapFrom(s => s.CustomerStatus.ToString()))
            .ForMember(d => d.TotalPurchase,
                opt => opt.MapFrom(s => s.Orders != null
                    ? s.Orders.Sum(o => o.TotalAmount)
                    : 0));
    }
}