using AutoMapper;
using StoreManagement.Application.Models.Orders;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class OrderProfile : Profile
{
    public OrderProfile()
    {

        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.CustomerFullName, opt => opt.MapFrom(src => src.Customer.CustomerName))
            .ForMember(dest => dest.SellerFullName, opt => opt.MapFrom(src => src.Employee.FullName))
            .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.OrderItems))
            .ForMember(dest => dest.CustomerPhoneNumber, opt => opt.MapFrom(src => src.Customer.PhoneNumber));

        CreateMap<OrderItem, OrderProductDto>()
            .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.ProductId));
    }
}   