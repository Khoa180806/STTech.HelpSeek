using Abp.AutoMapper;
using STTech.HelpSeek.Sessions.Dto;

namespace STTech.HelpSeek.Web.Views.Shared.Components.TenantChange;

[AutoMapFrom(typeof(GetCurrentLoginInformationsOutput))]
public class TenantChangeViewModel
{
    public TenantLoginInfoDto Tenant { get; set; }
}
