using System.Threading.Tasks;
using IdentityEmail.Context;
using IdentityEmail.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityEmail.Controllers
{
    public class MessageController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;
        public MessageController(EmailContext context,UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public IActionResult Inbox()
        {
            var values = _context.Messages.ToList();
            return View(values);
        }
        public async Task<IActionResult> SendBox()
        {
            var value = await _userManager.GetUserAsync(User);
            var messageList = _context.Messages.Where(m => m.SenderEmail == value.Email).ToList();
            if(messageList!=null)
            {
                return View(messageList);
            }
            return View();
        }

        [HttpGet]
        public IActionResult CreateMessage()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateMessage(Message message)
        {
            var values = await _userManager.GetUserAsync(User);
            if (values != null)
            {
                message.SendDate = DateTime.Now;
                message.SenderEmail = values.Email;
                message.IsRead = false;
                message.CategoryId = 1;
                _context.Messages.Add(message);
                _context.SaveChanges();
                return RedirectToAction("Sendbox");
            }
            return View();
        }
    }
}
