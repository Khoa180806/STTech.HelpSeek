using Abp.Application.Services;
using Abp.Application.Services.Dto;
using STTech.HelpSeek.SupportTickets.Dto;
using System.Threading.Tasks;

namespace STTech.HelpSeek.SupportTickets;

public interface ISupportTicketAppService : IAsyncCrudAppService<SupportTicketDto, int, PagedSupportTicketResultRequestDto, CreateSupportTicketDto, SupportTicketDto>
{
    Task<PagedResultDto<SupportTicketDto>> GetMyTicketsAsync(PagedSupportTicketResultRequestDto input);

    Task<SupportTicketDto> UpdateStatusAsync(UpdateTicketStatusDto input);
}
