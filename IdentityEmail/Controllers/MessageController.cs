using Microsoft.AspNetCore.Mvc;

namespace IdentityEmail.Controllers
{
    public class MessageController : Controller
    {
        public IActionResult Inbox()
        {
            return View();
        }
        public IActionResult SendBox()
        {
            return View();
        }
        public IActionResult CreateMessage()
        {
            return View();
        }
    }
}
