using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace STTech.HelpSeek.Controllers
{
    public abstract class HelpSeekControllerBase : AbpController
    {
        protected HelpSeekControllerBase()
        {
            LocalizationSourceName = HelpSeekConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
