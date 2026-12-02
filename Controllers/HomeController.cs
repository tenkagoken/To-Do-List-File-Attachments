using Microsoft.AspNetCore.Mvc;

namespace TodoAttachmentTask.Controllers;

public class HomeController : Controller
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
