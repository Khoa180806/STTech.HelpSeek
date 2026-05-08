using Abp.Application.Services.Dto;
using STTech.HelpSeek.SupportTickets;

namespace STTech.HelpSeek.SupportTickets.Dto;

public class PagedSupportTicketResultRequestDto : PagedResultRequestDto
{
    public string Keyword { get; set; }

    public TicketStatus? Status { get; set; }
}
