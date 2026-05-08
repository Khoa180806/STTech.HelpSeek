using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using STTech.HelpSeek.SupportTickets;
using System;

namespace STTech.HelpSeek.SupportTickets.Dto;

[AutoMapFrom(typeof(SupportTicket))]
public class SupportTicketDto : EntityDto<int>
{
    public string Title { get; set; }

    public string Description { get; set; }

    public string Email { get; set; }

    public string ImagePath { get; set; }

    public TicketStatus Status { get; set; }

    public string AdminResponse { get; set; }

    public DateTime CreationTime { get; set; }

    public long? CreatorUserId { get; set; }
}
