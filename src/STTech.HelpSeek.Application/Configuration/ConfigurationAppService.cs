using Abp.Authorization;
using Abp.Runtime.Session;
using STTech.HelpSeek.Configuration.Dto;
using System.Threading.Tasks;

namespace STTech.HelpSeek.Configuration;

[AbpAuthorize]
public class ConfigurationAppService : HelpSeekAppServiceBase, IConfigurationAppService
{
    public async Task ChangeUiTheme(ChangeUiThemeInput input)
    {
        await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
    }
}
