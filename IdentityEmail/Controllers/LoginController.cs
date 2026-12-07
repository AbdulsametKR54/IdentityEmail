using IdentityEmail.Entities;
using IdentityEmail.Models;
using IdentityEmail.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IdentityEmail.Controllers
{
    public class LoginController : Controller
    {
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailService _emailService;

        public LoginController(
            SignInManager<AppUser> signInManager,
            UserManager<AppUser> userManager,
            EmailService emailService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignIn(UserLoginViewModel userLoginViewModel)
        {
            if (!ModelState.IsValid)
                return View(userLoginViewModel);

            var user = await _userManager.FindByNameAsync(userLoginViewModel.Username)
                       ?? await _userManager.FindByEmailAsync(userLoginViewModel.Username);

            if (user == null)
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre yanlış.");
                return View(userLoginViewModel);
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                ModelState.AddModelError("", "Hesabınız kilitlenmiş. Lütfen daha sonra tekrar deneyin.");
                return View(userLoginViewModel);
            }

            if (!user.EmailConfirmed)
            {
                return RedirectToAction("ConfirmEmailCode", "Register", new { email = user.Email });
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!,
                userLoginViewModel.Password,
                userLoginViewModel.RememberMe,
                lockoutOnFailure: true
            );

            if (result.Succeeded)
            {
                return RedirectToAction("Inbox", "Message");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Hesabınız kilitlenmiş. Lütfen daha sonra tekrar deneyin.");
            }
            else
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre yanlış.");
            }

            return View(userLoginViewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("SignIn");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null)
            {
                string token = await _userManager.GeneratePasswordResetTokenAsync(user);
                string? resetLink = Url.Action(
                    action: nameof(ResetPassword),
                    controller: "Login",
                    values: new { email = user.Email, token },
                    protocol: Request.Scheme
                );

                if (!string.IsNullOrEmpty(resetLink))
                {
                    try
                    {
                        await _emailService.SendEmailAsync(
                            toEmail: user.Email!,
                            toName: $"{user.Name} {user.Surname}".Trim(),
                            subject: "Şifre Sıfırlama Bağlantısı",
                            bodyText: $"Şifrenizi sıfırlamak için bağlantıya tıklayın:\n\n{resetLink}"
                        );
                    }
                    catch
                    {
                        // Kullanıcı varlığını açığa çıkarmamak için aynı bilgilendirme mesajı devam eder
                    }
                }
            }

            TempData["InfoMessage"] = "Bu adres kayıtlıysa sıfırlama bağlantısı gönderildi.";
            return RedirectToAction(nameof(ForgotPassword));
        }

        [HttpGet]
        public IActionResult ResetPassword(string? email, string? token)
        {
            var model = new ResetPasswordViewModel
            {
                Email = email ?? string.Empty,
                Token = token ?? string.Empty
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "İşlem başarısız oldu.");
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(SignIn));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }
    }
}