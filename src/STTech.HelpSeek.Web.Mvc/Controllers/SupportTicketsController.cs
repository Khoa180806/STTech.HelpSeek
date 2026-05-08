using Abp.AspNetCore.Mvc.Authorization;
using STTech.HelpSeek.Authorization;
using STTech.HelpSeek.Controllers;
using STTech.HelpSeek.SupportTickets;
using STTech.HelpSeek.SupportTickets.Dto;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;

namespace STTech.HelpSeek.Web.Controllers;

[AbpMvcAuthorize]
public class SupportTicketsController : HelpSeekControllerBase
{
    private readonly ISupportTicketAppService _supportTicketAppService;
    private readonly IWebHostEnvironment _env;

    public SupportTicketsController(
        ISupportTicketAppService supportTicketAppService,
        IWebHostEnvironment env)
    {
        _supportTicketAppService = supportTicketAppService;
        _env = env;
    }

    [AbpMvcAuthorize(PermissionNames.Pages_SupportTickets)]
    public ActionResult Index()
    {
        return View();
    }

    public ActionResult MyTickets()
    {
        return View();
    }

    [HttpPost]
    public async Task<JsonResult> CreateTicketWithImage(CreateSupportTicketDto input, IFormFile ticketImage)
    {
        if (ticketImage != null && ticketImage.Length > 0)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "tickets");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(ticketImage.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await ticketImage.CopyToAsync(stream);
            }

            input.ImagePath = "/uploads/tickets/" + uniqueFileName;
        }

        var ticket = await _supportTicketAppService.CreateAsync(input);
        return Json(new { success = true, result = ticket });
    }
}
