using AutoMapper;
using STTech.HelpSeek.SupportTickets;

namespace STTech.HelpSeek.SupportTickets.Dto;

public class SupportTicketMapProfile : Profile
{
    public SupportTicketMapProfile()
    {
        CreateMap<CreateSupportTicketDto, SupportTicket>();
        CreateMap<SupportTicket, SupportTicketDto>();
    }
}
