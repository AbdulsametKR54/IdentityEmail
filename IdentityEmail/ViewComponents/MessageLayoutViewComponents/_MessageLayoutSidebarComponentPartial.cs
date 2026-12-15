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
            List<object> userCategoryStats = new List<object>();

            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user != null && !string.IsNullOrWhiteSpace(user.Email))
            {
                var deletedMessageIds = await _context.MessageUsers
                    .Where(mu => (mu.UserId == user.Id && mu.IsDeleted) || mu.UserId == null)
                    .Select(mu => mu.MessageId)
                    .ToListAsync();

                unReadMessageCount = await _context.Messages
                    .CountAsync(m => m.ReceiverEmail == user.Email &&
                                     !m.IsRead &&
                                     !m.IsDraft &&
                                     !deletedMessageIds.Contains(m.MessageId));

                // Sadece oturum açan kullanıcının mesajlarına göre kategori + o kullanıcının count değeri
                var userCategoryCounts = await _context.Messages
                .Where(m => !m.IsDraft &&
                            m.CategoryId > 0 &&
                            !deletedMessageIds.Contains(m.MessageId) &&
                            m.ReceiverEmail == user.Email)
                .GroupBy(m => m.CategoryId)
                .OrderByDescending(g => g.Count())
                .Select(g => new
                {
                    CategoryId = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

                var ids = userCategoryCounts.Select(x => x.CategoryId).ToList();

                var categories = await _context.Categories
                    .Where(c => ids.Contains(c.CategoryId))
                    .ToListAsync();

                userCategoryStats = userCategoryCounts
                    .Join(
                        categories,
                        stat => stat.CategoryId,
                        cat => cat.CategoryId,
                        (stat, cat) => (object)new
                        {
                            Category = cat,
                            Count = stat.Count
                        })
                    .ToList();
            }

            ViewBag.UnreadCount = unReadMessageCount;
            ViewBag.Categories = userCategoryStats;
            return View();
        }
    }
}
