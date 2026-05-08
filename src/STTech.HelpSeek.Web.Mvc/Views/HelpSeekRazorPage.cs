using Abp.AspNetCore.Mvc.Views;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Mvc.Razor.Internal;

namespace STTech.HelpSeek.Web.Views;

public abstract class HelpSeekRazorPage<TModel> : AbpRazorPage<TModel>
{
    [RazorInject]
    public IAbpSession AbpSession { get; set; }

    protected HelpSeekRazorPage()
    {
        LocalizationSourceName = HelpSeekConsts.LocalizationSourceName;
    }
}
