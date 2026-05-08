using Abp.AspNetCore.Mvc.Authorization;
using STTech.HelpSeek.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace STTech.HelpSeek.Web.Controllers;

[AbpMvcAuthorize]
public class AboutController : HelpSeekControllerBase
{
    public ActionResult Index()
    {
        return View();
    }
}
