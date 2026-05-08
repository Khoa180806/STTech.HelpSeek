using Abp.AspNetCore.Mvc.ViewComponents;

namespace STTech.HelpSeek.Web.Views;

public abstract class HelpSeekViewComponent : AbpViewComponent
{
    protected HelpSeekViewComponent()
    {
        LocalizationSourceName = HelpSeekConsts.LocalizationSourceName;
    }
}
