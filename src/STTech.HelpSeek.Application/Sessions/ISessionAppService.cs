using Abp.Application.Services;
using STTech.HelpSeek.Sessions.Dto;
using System.Threading.Tasks;

namespace STTech.HelpSeek.Sessions;

public interface ISessionAppService : IApplicationService
{
    Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
}
