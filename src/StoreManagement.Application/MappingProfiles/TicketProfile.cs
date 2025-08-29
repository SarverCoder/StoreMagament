using AutoMapper;
using StoreManagement.Application.Models.Tickets;
using StoreManagement.Application.Models.Tickets.TiketMessages;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class TicketProfile : Profile    
{
    public TicketProfile()
    {
        CreateMap<Ticket, TicketDto>()
            .ForMember(dest => dest.TicketMessages, opt => opt.MapFrom(x => x.Messages))
            .ReverseMap()
            .ForMember(dest => dest.Messages, opt => opt.MapFrom(src => src.TicketMessages));


        CreateMap<CreateTicketDto, Ticket>();

        CreateMap<TicketMessage, TicketMessageDto>().ReverseMap();
        CreateMap<CreateTicketMessageDto, TicketMessage>();

    }
    
}