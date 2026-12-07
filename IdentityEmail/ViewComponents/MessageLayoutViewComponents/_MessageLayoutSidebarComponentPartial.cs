using IdentityEmail.Context;
using IdentityEmail.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityEmail.ViewComponents.MessageLayoutViewComponents
{
    public class _MessageLayoutSidebarComponentPartial:ViewComponent
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailContext _context;
        public _MessageLayoutSidebarComponentPartial(UserManager<AppUser> userManager, EmailContext context)
        {
            _userManager = userManager;
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            int unReadMessageCount = 0;
            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user != null && !string.IsNullOrWhiteSpace(user.Email))
            {
                unReadMessageCount = await _context.Messages.CountAsync(m => m.ReceiverEmail == user.Email && !m.IsRead);
            }

            ViewBag.UnreadCount = unReadMessageCount;
            return View();
        }
    }
}
