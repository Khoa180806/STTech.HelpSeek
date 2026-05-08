using Abp.Application.Services;
using STTech.HelpSeek.Authorization.Accounts.Dto;
using System.Threading.Tasks;

namespace STTech.HelpSeek.Authorization.Accounts;

public interface IAccountAppService : IApplicationService
{
    Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

    Task<RegisterOutput> Register(RegisterInput input);
}
