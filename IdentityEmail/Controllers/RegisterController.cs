using System.Security.Cryptography;
using IdentityEmail.Entities;
using IdentityEmail.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MimeKit;

namespace IdentityEmail.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        public RegisterController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(UserRegisterViewModal userRegisterViewModal)
        {
            DateTime currentTime = DateTime.Now;
            if (!ModelState.IsValid)
            {
                return View(userRegisterViewModal);
            }

            Random random = new Random();
            int validationCode = random.Next(100000, 1000000);

            AppUser appUser = new AppUser()
            {
                Name = userRegisterViewModal.Name,
                Surname = userRegisterViewModal.Surname,
                Email = userRegisterViewModal.Email,
                UserName = userRegisterViewModal.Username,
                ValidCode = validationCode,
                ValidCodeSentAt = currentTime.AddMinutes(5) // Set the expiration time for the validation code
            };

            var result = await _userManager.CreateAsync(appUser, userRegisterViewModal.Password);
            if (result.Succeeded)
            {
                MimeMessage mimeMessage = new MimeMessage();

                MailboxAddress mailboxAddressFrom = new MailboxAddress("Identity Postane", "itstajyer71@gmail.com");
                MailboxAddress mailboxAddressTo = new MailboxAddress(userRegisterViewModal.Name + " " + userRegisterViewModal.Surname, userRegisterViewModal.Email);

                mimeMessage.From.Add(mailboxAddressFrom);
                mimeMessage.To.Add(mailboxAddressTo); 
                mimeMessage.Subject = "Doğrulama Kodu";

                var bodyBuilder = new BodyBuilder();
                bodyBuilder.TextBody = "Doğrulama Kodunuz: " + validationCode;
                mimeMessage.Body = bodyBuilder.ToMessageBody();

                using (SmtpClient smtpClient = new SmtpClient())
                {
                    await smtpClient.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                  
                    await smtpClient.AuthenticateAsync("itstajyer71@gmail.com", "vfikeqgjhwbckfow");
                    await smtpClient.SendAsync(mimeMessage);
                    await smtpClient.DisconnectAsync(true);
                }

                return RedirectToAction("ConfirmEmailCode", new { email = userRegisterViewModal.Email });
            }
            else
            {
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }

            return View(userRegisterViewModal);
        }

        [HttpGet]
        public IActionResult ConfirmEmailCode(string email)
        {
            var model = new UserRegisterViewModal
            {
                Email = email
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ConfirmEmailCode(UserRegisterViewModal model, int code)
        {
            DateTime currentTime= DateTime.Now;
            var user = _userManager.Users.FirstOrDefault(x => x.Email == model.Email);
            if (user == null) 
                return View(model);
            if(user.ValidCodeSentAt>=currentTime)
            {
                if (user.ValidCode == code)
                {
                    user.EmailConfirmed = true;
                    await _userManager.UpdateAsync(user);
                    return RedirectToAction("SignIn", "Login");
                }
                else
                {
                     ModelState.AddModelError("", "Doğrulama kodu hatalı.");
                }
            }
            else
            {
                ModelState.AddModelError("", "Doğrulama kodu süresi dolmuş.");
            }
                return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResendCode(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return RedirectToAction("ConfirmEmailCode", new { email });

            var user = await _userManager.FindByEmailAsync(email);
            if (user != null && !user.EmailConfirmed)
            {
                int newCode = RandomNumberGenerator.GetInt32(100000, 1000000);

                user.ValidCode = newCode;
                user.ValidCodeSentAt = DateTime.Now.AddMinutes(5);
                await _userManager.UpdateAsync(user);

                try
                {
                    var mimeMessage = new MimeMessage();
                    mimeMessage.From.Add(new MailboxAddress("Identity Postane", "itstajyer71@gmail.com"));
                    mimeMessage.To.Add(new MailboxAddress($"{user.Name} {user.Surname}", user.Email));
                    mimeMessage.Subject = "Doğrulama Kodu";

                    var bodyBuilder = new BodyBuilder
                    {
                        TextBody = $"Doğrulama Kodunuz: {newCode}"
                    };
                    mimeMessage.Body = bodyBuilder.ToMessageBody();

                    using (var smtpClient = new SmtpClient())
                    {
                        await smtpClient.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                        await smtpClient.AuthenticateAsync("itstajyer71@gmail.com", "vfikeqgjhwbckfow");
                        await smtpClient.SendAsync(mimeMessage);
                        await smtpClient.DisconnectAsync(true);
                    }

                    // Mail gerçekten gönderildikten sonra başarı mesajını ekle
                    TempData["SuccessMessage"] = "Yeni doğrulama kodu e-posta adresinize gönderildi.";
                }
                catch
                {
                    TempData["ErrorMessage"] = "E-posta gönderilirken bir hata oluştu. Lütfen tekrar deneyin.";
                }
            }

            return RedirectToAction("ConfirmEmailCode", new { email = email });
        }
    }
}