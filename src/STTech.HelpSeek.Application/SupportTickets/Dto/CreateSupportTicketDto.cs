using Abp.AutoMapper;
using STTech.HelpSeek.SupportTickets;
using System.ComponentModel.DataAnnotations;

namespace STTech.HelpSeek.SupportTickets.Dto;

[AutoMapTo(typeof(SupportTicket))]
public class CreateSupportTicketDto
{
    [Required]
    [StringLength(SupportTicket.MaxTitleLength)]
    public string Title { get; set; }

    [Required]
    public string Description { get; set; }

    [StringLength(SupportTicket.MaxEmailLength)]
    [EmailAddress]
    public string Email { get; set; }

    public string ImagePath { get; set; }
}
