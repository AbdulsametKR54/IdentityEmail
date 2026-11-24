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
                ValidCode = validationCode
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
                  
                    await smtpClient.AuthenticateAsync("itstajyer71@gmail.com", "qhvp sdku ekqa edmb");
                    await smtpClient.SendAsync(mimeMessage);
                    await smtpClient.DisconnectAsync(true);
                }

                return RedirectToAction("SignIn", "Login");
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
    }
}