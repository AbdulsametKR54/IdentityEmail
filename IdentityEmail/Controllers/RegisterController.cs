using System.Security.Cryptography;
using IdentityEmail.Entities;
using IdentityEmail.Models;
using IdentityEmail.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IdentityEmail.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailService _emailService;

        public RegisterController(UserManager<AppUser> userManager, EmailService emailService)
        {
            _userManager = userManager;
            _emailService = emailService;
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

            int validationCode = RandomNumberGenerator.GetInt32(100000, 1000000);
            DateTime expirationTime = DateTime.Now.AddMinutes(5);

            AppUser appUser = new AppUser
            {
                Name = userRegisterViewModal.Name,
                Surname = userRegisterViewModal.Surname,
                Email = userRegisterViewModal.Email,
                UserName = userRegisterViewModal.Username,
                ValidCode = validationCode,
                ValidCodeSentAt = expirationTime
            };

            var result = await _userManager.CreateAsync(appUser, userRegisterViewModal.Password);
            if (result.Succeeded)
            {
                try
                {
                    await _emailService.SendEmailAsync(
                        toEmail: appUser.Email!,
                        toName: $"{appUser.Name} {appUser.Surname}".Trim(),
                        subject: "Doğrulama Kodu",
                        bodyText: $"Doğrulama Kodunuz: {validationCode}"
                    );
                }
                catch
                {
                    TempData["ErrorMessage"] = "Kullanıcı oluşturuldu ancak doğrulama e-postası gönderilemedi. Yeni kod isteyebilirsiniz.";
                }

                return RedirectToAction(nameof(ConfirmEmailCode), new { email = userRegisterViewModal.Email });
            }

            foreach (var item in result.Errors)
            {
                ModelState.AddModelError("", item.Description);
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
            if (string.IsNullOrWhiteSpace(model.Email))
            {
                ModelState.AddModelError("", "E-posta adresi bulunamadı.");
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Kullanıcı bulunamadı.");
                return View(model);
            }

            if (user.ValidCodeSentAt >= DateTime.Now)
            {
                if (user.ValidCode == code)
                {
                    user.EmailConfirmed = true;
                    await _userManager.UpdateAsync(user);
                    return RedirectToAction("SignIn", "Login");
                }

                ModelState.AddModelError("", "Doğrulama kodu hatalı.");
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
                return RedirectToAction(nameof(ConfirmEmailCode), new { email });

            var user = await _userManager.FindByEmailAsync(email);
            if (user != null && !user.EmailConfirmed)
            {
                int newCode = RandomNumberGenerator.GetInt32(100000, 1000000);

                user.ValidCode = newCode;
                user.ValidCodeSentAt = DateTime.Now.AddMinutes(5);
                await _userManager.UpdateAsync(user);

                try
                {
                    await _emailService.SendEmailAsync(
                        toEmail: user.Email!,
                        toName: $"{user.Name} {user.Surname}".Trim(),
                        subject: "Doğrulama Kodu",
                        bodyText: $"Doğrulama Kodunuz: {newCode}"
                    );

                    TempData["SuccessMessage"] = "Yeni doğrulama kodu e-posta adresinize gönderildi.";
                }
                catch
                {
                    TempData["ErrorMessage"] = "E-posta gönderilirken bir hata oluştu. Lütfen tekrar deneyin.";
                }
            }

            return RedirectToAction(nameof(ConfirmEmailCode), new { email });
        }
    }
}