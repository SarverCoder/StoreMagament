using AutoMapper;
using StoreManagement.Application.Models.Chats;
using StoreManagement.Application.Models.Chats.ChatMessages;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.MappingProfiles;

public class ChatProfile : Profile
{
    public ChatProfile()
    {
        CreateMap<CreateChatDto, Chat>();

        CreateMap<Chat, ChatWithMessageDto>()
            .ForMember(dest => dest.ChatMessages, opt => opt.MapFrom(x => x.Messages))
            .ReverseMap()
            .ForMember(dest => dest.Messages, opt => opt.MapFrom(src => src.ChatMessages));

        CreateMap<Chat, ChatDto>();


        CreateMap<ChatMessage, ChatMessageDto>().ReverseMap();
        CreateMap<CreateChatMessageDto, ChatMessage>();
    }
}