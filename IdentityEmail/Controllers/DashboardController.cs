using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using IdentityEmail.Context;
using IdentityEmail.Entities;
using IdentityEmail.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityEmail.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public DashboardController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private static string GetCategoryColor(string? categoryName)
        {
            var tr = new CultureInfo("tr-TR");
            return categoryName?.Trim().ToLower(tr) switch
            {
                "iş ve kariyer" or "iş" => "#4A6FA5",
                "kişisel" => "#5B8C5A",
                "önemli" => "#B5564D",
                "eğitim" => "#B8863B",
                "finans" or "destek" => "#3F7F8C",
                "fatura" => "#B8863B",
                "sosyal ve etkinlik" => "#5B8C5A",
                "bildirimler" or "duyurular" => "#B5564D",
                "teknoloji" => "#4A6FA5",
                _ => "#7A7F85"
            };
        }

        [HttpGet]
        public async Task<IActionResult> Index(int days = 7)
        {
            var allowedDays = new[] { 7, 14, 30, 60 };
            var selectedDays = allowedDays.Contains(days) ? days : 7;

            var user = await _userManager.GetUserAsync(User);
            if (user == null || string.IsNullOrWhiteSpace(user.Email))
            {
                return View(new DashboardViewModel { SelectedDays = selectedDays });
            }

            var userEmail = user.Email;

            var deletedMessageIds = await _context.MessageUsers
                .Where(mu => (mu.UserId == user.Id && mu.IsDeleted) || mu.UserId == null)
                .Select(mu => mu.MessageId)
                .ToListAsync();

            var inboxMessages = await _context.Messages
                .Include(m => m.Category)
                .Where(m => m.ReceiverEmail == userEmail &&
                            !m.IsDraft &&
                            !deletedMessageIds.Contains(m.MessageId))
                .ToListAsync();

            var sentMessages = await _context.Messages
                .Include(m => m.Category)
                .Where(m => m.SenderEmail == userEmail &&
                            !m.IsDraft &&
                            !deletedMessageIds.Contains(m.MessageId))
                .ToListAsync();

            var draftCount = await _context.Messages
                .CountAsync(m => m.SenderEmail == userEmail && m.IsDraft);

            var starredCount = await _context.MessageUsers
                .CountAsync(mu => mu.UserId == user.Id && mu.IsStared && !mu.IsDeleted);

            var deletedCount = await _context.MessageUsers
                .CountAsync(mu => mu.UserId == user.Id && mu.IsDeleted);

            // Seçilen gün aralığı (7 / 14 / 30 / 60): Yalnızca mesaj olan günler
            var tr = new CultureInfo("tr-TR");
            var startDate = DateTime.Today.AddDays(-(selectedDays - 1));

            var filteredInbox = inboxMessages.Where(m => m.SendDate.Date >= startDate).ToList();
            var filteredSent = sentMessages.Where(m => m.SendDate.Date >= startDate).ToList();

            var activeDates = filteredInbox.Select(m => m.SendDate.Date)
                .Union(filteredSent.Select(m => m.SendDate.Date))
                .OrderBy(d => d)
                .ToList();

            var activeTrafficDays = activeDates.Select(day => new DailyTrafficPoint
            {
                Date = day,
                Label = day.ToString("d MMM", tr),
                IncomingCount = filteredInbox.Count(m => m.SendDate.Date == day),
                OutgoingCount = filteredSent.Count(m => m.SendDate.Date == day)
            }).ToList();

            // Genel aktif mesajlara göre Etiket / Kategori dağılımı
            var allUserActiveMessages = inboxMessages.Concat(sentMessages).ToList();
            var categoryDistribution = allUserActiveMessages
                .Where(m => m.CategoryId > 0 && m.Category != null)
                .GroupBy(m => new { m.CategoryId, m.Category!.CategoryName })
                .OrderByDescending(g => g.Count())
                .Select(g => new CategoryChartItem
                {
                    CategoryId = g.Key.CategoryId,
                    CategoryName = g.Key.CategoryName,
                    Count = g.Count(),
                    ColorHex = GetCategoryColor(g.Key.CategoryName)
                })
                .ToList();

            var unreadInbox = inboxMessages.Count(m => !m.IsRead);
            var readInbox = inboxMessages.Count(m => m.IsRead);

            var vm = new DashboardViewModel
            {
                SelectedDays = selectedDays,
                InboxCount = inboxMessages.Count,
                SentCount = sentMessages.Count,
                UnreadCount = unreadInbox,
                StarredCount = starredCount,
                DraftCount = draftCount,
                DeletedCount = deletedCount,
                ReadInboxCount = readInbox,
                UnreadInboxCount = unreadInbox,
                ActiveTrafficDays = activeTrafficDays,
                CategoryDistribution = categoryDistribution
            };

            return View(vm);
        }
    }
}