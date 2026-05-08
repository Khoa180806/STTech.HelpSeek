using Abp.Web.Security.AntiForgery;
using STTech.HelpSeek.Controllers;
using Microsoft.AspNetCore.Antiforgery;

namespace STTech.HelpSeek.Web.Host.Controllers
{
    public class AntiForgeryController : HelpSeekControllerBase
    {
        private readonly IAntiforgery _antiforgery;
        private readonly IAbpAntiForgeryManager _antiForgeryManager;

        public AntiForgeryController(IAntiforgery antiforgery, IAbpAntiForgeryManager antiForgeryManager)
        {
            _antiforgery = antiforgery;
            _antiForgeryManager = antiForgeryManager;
        }

        public void GetToken()
        {
            _antiforgery.SetCookieTokenAndHeader(HttpContext);
        }

        public void SetCookie()
        {
            _antiForgeryManager.SetCookie(HttpContext);
        }
    }
}
