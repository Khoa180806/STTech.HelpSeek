using STTech.HelpSeek.SupportTickets;
using System.ComponentModel.DataAnnotations;

namespace STTech.HelpSeek.SupportTickets.Dto;

public class UpdateTicketStatusDto
{
    public int Id { get; set; }

    [Required]
    public TicketStatus Status { get; set; }

    public string AdminResponse { get; set; }
}
