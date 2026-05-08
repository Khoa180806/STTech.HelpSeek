using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Abp.Runtime.Session;
using STTech.HelpSeek.Authorization;
using STTech.HelpSeek.SupportTickets.Dto;
using System.Linq;
using System.Threading.Tasks;

namespace STTech.HelpSeek.SupportTickets;

[AbpAuthorize]
public class SupportTicketAppService : AsyncCrudAppService<SupportTicket, SupportTicketDto, int, PagedSupportTicketResultRequestDto, CreateSupportTicketDto, SupportTicketDto>, ISupportTicketAppService
{
    public SupportTicketAppService(IRepository<SupportTicket, int> repository)
        : base(repository)
    {
    }

    protected override IQueryable<SupportTicket> CreateFilteredQuery(PagedSupportTicketResultRequestDto input)
    {
        return Repository.GetAll()
            .WhereIf(!input.Keyword.IsNullOrWhiteSpace(),
                x => x.Title.Contains(input.Keyword))
            .WhereIf(input.Status.HasValue,
                x => x.Status == input.Status.Value);
    }

    protected override IQueryable<SupportTicket> ApplySorting(IQueryable<SupportTicket> query, PagedSupportTicketResultRequestDto input)
    {
        return query.OrderByDescending(x => x.CreationTime);
    }

    [AbpAuthorize(PermissionNames.Pages_SupportTickets_Delete)]
    public override Task DeleteAsync(EntityDto<int> input)
    {
        return base.DeleteAsync(input);
    }

    public async Task<PagedResultDto<SupportTicketDto>> GetMyTicketsAsync(PagedSupportTicketResultRequestDto input)
    {
        var currentUserId = AbpSession.GetUserId();

        var query = Repository.GetAll()
            .Where(x => x.CreatorUserId == currentUserId)
            .WhereIf(!input.Keyword.IsNullOrWhiteSpace(),
                x => x.Title.Contains(input.Keyword))
            .WhereIf(input.Status.HasValue,
                x => x.Status == input.Status.Value);

        var totalCount = await AsyncQueryableExecuter.CountAsync(query);

        query = query.OrderByDescending(x => x.CreationTime);
        query = query.Skip(input.SkipCount).Take(input.MaxResultCount);

        var entities = await AsyncQueryableExecuter.ToListAsync(query);
        var dtos = ObjectMapper.Map<System.Collections.Generic.List<SupportTicketDto>>(entities);

        return new PagedResultDto<SupportTicketDto>(totalCount, dtos);
    }

    [AbpAuthorize(PermissionNames.Pages_SupportTickets_Edit)]
    public async Task<SupportTicketDto> UpdateStatusAsync(UpdateTicketStatusDto input)
    {
        var ticket = await Repository.GetAsync(input.Id);
        ticket.Status = input.Status;
        ticket.AdminResponse = input.AdminResponse;
        await Repository.UpdateAsync(ticket);

        return ObjectMapper.Map<SupportTicketDto>(ticket);
    }
}
