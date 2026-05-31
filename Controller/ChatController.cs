using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowerShop.Controllers;

[AllowAnonymous]
public class ChatController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
