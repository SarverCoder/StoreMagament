using AutoMapper;
using StoreManagement.Application.Models.Conversations;
using StoreManagement.Application.Models.Conversations.ConversationMessages;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class ConversationProfile : Profile
{
    public ConversationProfile()
    {
        CreateMap<CreateConversationDto, Conversation>();

        CreateMap<Conversation, ConversationWithMessageDto>()
            .ForMember(dest => dest.ConversationMessages, opt => opt.MapFrom(x => x.Messages))
            .ReverseMap()
            .ForMember(dest => dest.Messages, opt => opt.MapFrom(src => src.ConversationMessages));

        CreateMap<Conversation, ConversationDto>();

        CreateMap<ConversationMessage, ConversationMessageDto>().ReverseMap();
        CreateMap<CreateConversationMessageDto, ConversationMessage>();
    }
}