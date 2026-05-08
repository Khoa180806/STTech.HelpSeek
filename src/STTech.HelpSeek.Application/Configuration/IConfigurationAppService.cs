using STTech.HelpSeek.Configuration.Dto;
using System.Threading.Tasks;

namespace STTech.HelpSeek.Configuration;

public interface IConfigurationAppService
{
    Task ChangeUiTheme(ChangeUiThemeInput input);
}
