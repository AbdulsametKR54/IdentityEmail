using System;
using System.Linq;
using System.Threading.Tasks;
using IdentityEmail.Context;
using IdentityEmail.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IdentityEmail.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task LoadCategoriesViewBag(int? selectedCategoryId = null)
        {
            var categories = await _context.Categories
                .OrderBy(c => c.CategoryId)
                .ToListAsync();

            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName", selectedCategoryId);
        }

        public async Task<IActionResult> Inbox(int? categoryId = null, string? search = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return View(null);
            }

            var deletedMessageIds = await _context.MessageUsers
                .Where(mu => (mu.UserId == user.Id && mu.IsDeleted) || mu.UserId == null)
                .Select(mu => mu.MessageId)
                .ToListAsync();

            var starredMessageIds = await _context.MessageUsers
                .Where(mu => mu.UserId == user.Id && mu.IsStared && !mu.IsDeleted)
                .Select(mu => mu.MessageId)
                .ToListAsync();

            var query = _context.Messages
                .Include(m => m.Category)
                .Where(m => m.ReceiverEmail == user.Email &&
                            !deletedMessageIds.Contains(m.MessageId) &&
                            !m.IsDraft);

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(m => m.CategoryId == categoryId.Value);

                var activeCategory = await _context.Categories
                    .FirstOrDefaultAsync(c => c.CategoryId == categoryId.Value);

                if (activeCategory != null)
                {
                    ViewBag.ActiveCategoryName = activeCategory.CategoryName;
                }
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(m =>
                    (m.Subject != null && m.Subject.ToLower().Contains(term)) ||
                    (m.MessageDetail != null && m.MessageDetail.ToLower().Contains(term)) ||
                    (m.SenderEmail != null && m.SenderEmail.ToLower().Contains(term)) ||
                    (m.Category != null && m.Category.CategoryName.ToLower().Contains(term)));
            }

            var messageList = await query
                .OrderByDescending(m => m.SendDate)
                .ToListAsync();

            ViewBag.FilterCategories = await _context.Categories
                .OrderBy(c => c.CategoryId)
                .ToListAsync();

            ViewBag.StarredMessageIds = starredMessageIds;
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SearchTerm = search;

            return View(messageList);
        }

        public async Task<IActionResult> SendBox(int? categoryId = null, string? search = null)
        {
            var value = await _userManager.GetUserAsync(User);
            if (value == null)
            {
                return View(null);
            }

            var deletedMessageIds = await _context.MessageUsers
                .Where(mu => (mu.UserId == value.Id && mu.IsDeleted) || mu.UserId == null)
                .Select(mu => mu.MessageId)
                .ToListAsync();

            var query = _context.Messages
                .Include(m => m.Category)
                .Include(m => m.MessageUsers.Where(mu => mu.UserId == value.Id && !mu.IsDeleted))
                .Where(m => m.SenderEmail == value.Email &&
                            !deletedMessageIds.Contains(m.MessageId) &&
                            !m.IsDraft);

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(m => m.CategoryId == categoryId.Value);

                var activeCategory = await _context.Categories
                    .FirstOrDefaultAsync(c => c.CategoryId == categoryId.Value);

                if (activeCategory != null)
                {
                    ViewBag.ActiveCategoryName = activeCategory.CategoryName;
                }
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(m =>
                    (m.Subject != null && m.Subject.ToLower().Contains(term)) ||
                    (m.MessageDetail != null && m.MessageDetail.ToLower().Contains(term)) ||
                    (m.ReceiverEmail != null && m.ReceiverEmail.ToLower().Contains(term)) ||
                    (m.Category != null && m.Category.CategoryName.ToLower().Contains(term)));
            }

            var messageList = await query
                .OrderByDescending(m => m.SendDate)
                .ToListAsync();

            ViewBag.FilterCategories = await _context.Categories
                .OrderBy(c => c.CategoryId)
                .ToListAsync();

            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SearchTerm = search;

            return View(messageList);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string? q)
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.SearchQuery = q ?? string.Empty;

            if (user == null || string.IsNullOrWhiteSpace(user.Email))
            {
                return View(new List<Message>());
            }

            var queryText = q?.Trim();
            if (string.IsNullOrWhiteSpace(queryText))
            {
                return View(new List<Message>());
            }

            var deletedMessageIds = await _context.MessageUsers
                .Where(mu => (mu.UserId == user.Id && mu.IsDeleted) || mu.UserId == null)
                .Select(mu => mu.MessageId)
                .ToListAsync();

            var term = queryText.ToLower();

            var results = await _context.Messages
                .Include(m => m.Category)
                .Where(m => !deletedMessageIds.Contains(m.MessageId) &&
                            (m.ReceiverEmail == user.Email || m.SenderEmail == user.Email) &&
                            ((m.Subject != null && m.Subject.ToLower().Contains(term)) ||
                             (m.MessageDetail != null && m.MessageDetail.ToLower().Contains(term)) ||
                             (m.SenderEmail != null && m.SenderEmail.ToLower().Contains(term)) ||
                             (m.ReceiverEmail != null && m.ReceiverEmail.ToLower().Contains(term)) ||
                             (m.Category != null && m.Category.CategoryName.ToLower().Contains(term))))
                .OrderByDescending(m => m.SendDate)
                .ToListAsync();

            return View(results);
        }

        [HttpGet]
        public async Task<IActionResult> CreateMessage(string? replyTo = null, string? subject = null, int? forwardId = null, int? draftId = null)
        {
            var user = await _userManager.GetUserAsync(User);

            if (draftId.HasValue && user != null && !string.IsNullOrWhiteSpace(user.Email))
            {
                var draft = await _context.Messages
                    .FirstOrDefaultAsync(m => m.MessageId == draftId.Value &&
                                              m.SenderEmail == user.Email &&
                                              m.IsDraft == true);

                if (draft != null)
                {
                    await LoadCategoriesViewBag(draft.CategoryId > 0 ? draft.CategoryId : 1);
                    return View(draft);
                }
            }

            var model = new Message
            {
                CategoryId = 1
            };

            if (!string.IsNullOrWhiteSpace(replyTo))
            {
                model.ReceiverEmail = replyTo;
                model.Subject = subject ?? string.Empty;
            }
            else if (forwardId.HasValue && user != null && !string.IsNullOrWhiteSpace(user.Email))
            {
                var original = await _context.Messages
                    .FirstOrDefaultAsync(m => m.MessageId == forwardId.Value &&
                        (m.ReceiverEmail == user.Email || m.SenderEmail == user.Email));

                if (original != null)
                {
                    model.CategoryId = original.CategoryId > 0 ? original.CategoryId : 1;
                    model.Subject = original.Subject.StartsWith("İlt:", StringComparison.OrdinalIgnoreCase)
                        ? original.Subject
                        : $"İlt: {original.Subject}";

                    model.MessageDetail =
                        $"\n\n---------- İletilen Mesaj ----------\n" +
                        $"Kimden: {original.SenderEmail}\n" +
                        $"Tarih: {original.SendDate:dd.MM.yyyy HH:mm}\n" +
                        $"Konu: {original.Subject}\n\n" +
                        $"{original.MessageDetail}";
                }
            }

            await LoadCategoriesViewBag(model.CategoryId);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMessage(Message message)
        {
            var values = await _userManager.GetUserAsync(User);
            var messageController = await _userManager.FindByEmailAsync(message.ReceiverEmail);
            if (messageController != null)
            {
                if (values != null)
                {
                    message.SendDate = DateTime.Now;
                    message.SenderEmail = values.Email;
                    message.IsRead = false;
                    message.IsDraft = false;
                    message.CategoryId = message.CategoryId > 0 ? message.CategoryId : 1;
                    _context.Messages.Add(message);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "İletiniz başarıyla gönderildi.";
                    return RedirectToAction("SendBox");
                }
            }
            else
            {
                ModelState.AddModelError(nameof(message.ReceiverEmail), "Bu e-posta adresine sahip kayıtlı kullanıcı bulunamadı.");
            }

            await LoadCategoriesViewBag(message.CategoryId > 0 ? message.CategoryId : 1);
            return View(message);
        }

        [HttpGet]
        public async Task<IActionResult> MessageDetail(int id)
        {
            var value = await _userManager.GetUserAsync(User);
            if (value == null)
            {
                return View(null);
            }

            var message = await _context.Messages.FirstOrDefaultAsync(m => m.MessageId == id &&
                    (m.ReceiverEmail == value.Email || m.SenderEmail == value.Email));

            if (message == null)
            {
                return View((Message?)null);
            }

            if (message.ReceiverEmail == value.Email && !message.IsRead)
            {
                message.IsRead = true;
                await _context.SaveChangesAsync();
            }

            ViewBag.IsStarred = await _context.MessageUsers
                .AnyAsync(mu => mu.MessageId == id && mu.UserId == value.Id && mu.IsStared && !mu.IsDeleted);

            var referer = Request.Headers.Referer.ToString();
            ViewBag.ReturnUrl = Url.Action("Inbox", "Message");

            if (!string.IsNullOrWhiteSpace(referer) && Uri.TryCreate(referer, UriKind.Absolute, out var refererUri))
            {
                var localTarget = refererUri.PathAndQuery;
                if (refererUri.Host == Request.Host.Host && Url.IsLocalUrl(localTarget))
                {
                    ViewBag.ReturnUrl = localTarget;
                }
            }

            return View(message);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsUnread(int id)
        {
            var value = await _userManager.GetUserAsync(User);
            if (value == null)
            {
                return View(null);
            }

            var message = await _context.Messages.FirstOrDefaultAsync(m => m.MessageId == id &&
                    (m.ReceiverEmail == value.Email || m.SenderEmail == value.Email));

            if (message == null)
            {
                return View((Message?)null);
            }

            message.IsRead = false;
            await _context.SaveChangesAsync();
            return RedirectToAction("Inbox");
        }

        [HttpGet]
        public async Task<IActionResult> MarkedMessage()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return View(null);
            }
            var messages = await _context.MessageUsers.Where(mu => mu.IsStared == true && mu.UserId == user.Id && !mu.IsDeleted)
                .Include(mu => mu.Message)
                .OrderByDescending(m => m.Message.SendDate)
                .ToListAsync();
            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> MarkedMessage(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return View(null);
            }

            var message = await _context.Messages.FirstOrDefaultAsync(m => m.MessageId == id &&
                    (m.ReceiverEmail == user.Email || m.SenderEmail == user.Email));

            if (message == null)
            {
                return View((Message?)null);
            }

            var messageUser = await _context.MessageUsers.FirstOrDefaultAsync(mu => mu.MessageId == id && mu.UserId == user.Id);
            if (messageUser == null)
            {
                _context.MessageUsers.Add(new MessageUser
                {
                    MessageId = message.MessageId,
                    UserId = user.Id,
                    IsStared = true,
                    IsDeleted = false
                });
            }
            else
            {
                messageUser.IsStared = !messageUser.IsStared;
            }

            await _context.SaveChangesAsync();

            var referer = Request.Headers.Referer.ToString();
            if (!string.IsNullOrWhiteSpace(referer) && Uri.TryCreate(referer, UriKind.Absolute, out var uri))
            {
                var localTarget = uri.PathAndQuery;
                if (Url.IsLocalUrl(localTarget))
                {
                    return Redirect(localTarget);
                }
            }

            return RedirectToAction("MarkedMessage");
        }

        [HttpGet]
        public async Task<IActionResult> DeletedMessage()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return View(null);
            }
            var messages = await _context.MessageUsers.Where(mu => mu.IsDeleted == true && mu.UserId == user.Id)
                .Include(mu => mu.Message)
                .OrderByDescending(m => m.Message.SendDate)
                .ToListAsync();
            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> DeletedMessage(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return View(null);
            }

            var message = await _context.Messages.FirstOrDefaultAsync(m => m.MessageId == id &&
                    (m.ReceiverEmail == user.Email || m.SenderEmail == user.Email));

            if (message == null)
            {
                return View((Message?)null);
            }

            var messageUser = await _context.MessageUsers.FirstOrDefaultAsync(mu => mu.MessageId == id && mu.UserId == user.Id);
            if (messageUser == null)
            {
                _context.MessageUsers.Add(new MessageUser
                {
                    MessageId = message.MessageId,
                    UserId = user.Id,
                    IsStared = false,
                    IsDeleted = true
                });
            }
            else
            {
                messageUser.IsDeleted = !messageUser.IsDeleted;
            }

            await _context.SaveChangesAsync();

            var referer = Request.Headers.Referer.ToString();
            if (!string.IsNullOrWhiteSpace(referer) && Uri.TryCreate(referer, UriKind.Absolute, out var uri))
            {
                var localTarget = uri.PathAndQuery;
                if (Url.IsLocalUrl(localTarget))
                {
                    return Redirect(localTarget);
                }
            }

            return RedirectToAction("DeletedMessage");
        }

        [HttpPost]
        public async Task<IActionResult> EmptyTrash()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return View(null);
            }
            var messages = await _context.MessageUsers.Where(mu => mu.IsDeleted == true && mu.UserId == user.Id)
                .ToListAsync();
            foreach (var messageUser in messages)
            {
                messageUser.UserId = null;
                messageUser.User = null;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("DeletedMessage");
        }

        [HttpPost]
        public async Task<IActionResult> PermanentDeleteMessage(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return View(null);
            }
            var messages = await _context.MessageUsers.FirstOrDefaultAsync(mu => mu.IsDeleted == true && mu.UserId == user.Id && mu.MessageId == id);

            if (messages != null)
            {
                messages.UserId = null;
                messages.User = null;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("DeletedMessage");
        }

        [HttpGet]
        public async Task<IActionResult> IsDraft(int? categoryId = null, string? search = null)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return View(null);
            }

            var query = _context.Messages
                .Include(m => m.Category)
                .Where(m => m.SenderEmail == user.Email && m.IsDraft == true);

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(m => m.CategoryId == categoryId.Value);

                var activeCategory = await _context.Categories
                    .FirstOrDefaultAsync(c => c.CategoryId == categoryId.Value);

                if (activeCategory != null)
                {
                    ViewBag.ActiveCategoryName = activeCategory.CategoryName;
                }
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(m =>
                    (m.Subject != null && m.Subject.ToLower().Contains(term)) ||
                    (m.MessageDetail != null && m.MessageDetail.ToLower().Contains(term)) ||
                    (m.ReceiverEmail != null && m.ReceiverEmail.ToLower().Contains(term)) ||
                    (m.Category != null && m.Category.CategoryName.ToLower().Contains(term)));
            }

            var messages = await query
                .OrderByDescending(m => m.SendDate)
                .ToListAsync();

            ViewBag.FilterCategories = await _context.Categories
                .OrderBy(c => c.CategoryId)
                .ToListAsync();

            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SearchTerm = search;

            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> IsDraft(Message message)
        {
            var values = await _userManager.GetUserAsync(User);
            if (values == null || string.IsNullOrWhiteSpace(values.Email))
            {
                return RedirectToAction(nameof(IsDraft));
            }

            var receiver = message.ReceiverEmail?.Trim() ?? string.Empty;
            var subject = string.IsNullOrWhiteSpace(message.Subject) ? "(Konu Yok)" : message.Subject.Trim();
            var detail = message.MessageDetail?.Trim() ?? string.Empty;
            var selectedCategoryId = message.CategoryId > 0 ? message.CategoryId : 1;

            if (message.MessageId > 0)
            {
                var existingDraft = await _context.Messages
                    .FirstOrDefaultAsync(m => m.MessageId == message.MessageId &&
                                              m.SenderEmail == values.Email &&
                                              m.IsDraft == true);

                if (existingDraft != null)
                {
                    existingDraft.ReceiverEmail = receiver;
                    existingDraft.Subject = subject;
                    existingDraft.MessageDetail = detail;
                    existingDraft.CategoryId = selectedCategoryId;
                    existingDraft.SendDate = DateTime.Now;
                    existingDraft.IsDraft = true;

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Taslak güncellendi.";
                    return RedirectToAction(nameof(IsDraft));
                }
            }

            var newDraft = new Message
            {
                SenderEmail = values.Email,
                ReceiverEmail = receiver,
                Subject = subject,
                MessageDetail = detail,
                SendDate = DateTime.Now,
                IsRead = false,
                CategoryId = selectedCategoryId,
                IsDraft = true
            };

            _context.Messages.Add(newDraft);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "İleti taslaklara kaydedildi.";
            return RedirectToAction(nameof(IsDraft));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDraft(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return View(null);
            }
            var message = await _context.Messages.FirstOrDefaultAsync(m => m.IsDraft == true && m.SenderEmail == user.Email && m.MessageId == id);
            if (message != null)
            {
                _context.Messages.Remove(message);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Taslak silindi.";
            }
            return RedirectToAction(nameof(IsDraft));
        }

        [HttpPost]
        public async Task<IActionResult> SendDraft(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return View(null);
            }
            var message = await _context.Messages.FirstOrDefaultAsync(m => m.IsDraft == true && m.SenderEmail == user.Email && m.MessageId == id);
            if (message == null)
            {
                return RedirectToAction(nameof(IsDraft));
            }
            var receiverEmail = message.ReceiverEmail?.Trim();
            var receiverUser = string.IsNullOrWhiteSpace(receiverEmail)
                ? null
                : await _userManager.FindByEmailAsync(receiverEmail);

            if (receiverUser == null)
            {
                TempData["ErrorMessage"] = "Taslağı göndermek için geçerli ve kayıtlı bir alıcı e-posta adresi girmeniz gerekiyor.";
                return RedirectToAction(nameof(IsDraft));
            }

            message.ReceiverEmail = receiverUser.Email!;
            message.Subject = string.IsNullOrWhiteSpace(message.Subject) ? "(Konu Yok)" : message.Subject.Trim();
            message.MessageDetail = message.MessageDetail?.Trim() ?? string.Empty;
            message.IsDraft = false;
            message.SendDate = DateTime.Now;
            message.IsRead = false;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Taslak ileti başarıyla gönderildi.";
            return RedirectToAction("SendBox");
        }
    }
}