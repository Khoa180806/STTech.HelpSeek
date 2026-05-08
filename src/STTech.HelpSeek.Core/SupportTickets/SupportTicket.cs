using Abp.Domain.Entities.Auditing;
using System.ComponentModel.DataAnnotations;

namespace STTech.HelpSeek.SupportTickets;

public class SupportTicket : FullAuditedEntity<int>
{
    public const int MaxTitleLength = 255;
    public const int MaxEmailLength = 256;

    [Required]
    [StringLength(MaxTitleLength)]
    public string Title { get; set; }

    [Required]
    public string Description { get; set; }

    [StringLength(MaxEmailLength)]
    public string Email { get; set; }

    public string ImagePath { get; set; }

    public TicketStatus Status { get; set; } = TicketStatus.Open;

    public string AdminResponse { get; set; }
}
