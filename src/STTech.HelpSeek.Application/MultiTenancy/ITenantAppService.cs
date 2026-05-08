using Abp.Application.Services;
using STTech.HelpSeek.MultiTenancy.Dto;

namespace STTech.HelpSeek.MultiTenancy;

public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
{
}

