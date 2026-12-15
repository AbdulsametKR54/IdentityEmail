using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using IdentityEmail.Entities;
using IdentityEmail.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IdentityEmail.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IWebHostEnvironment _environment;

        public ProfileController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _environment = environment;
        }

        private static ProfileSettingsViewModel BuildViewModel(AppUser user)
        {
            return new ProfileSettingsViewModel
            {
                UserName = user.UserName,
                Email = user.Email,
                FirstName = user.Name ?? string.Empty,
                LastName = user.Surname ?? string.Empty,
                CurrentImageUrl = user.ImageUrl
            };
        }

        [HttpGet]
        public async Task<IActionResult> ProfileSettings()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Index", "Login");
            }

            return View(BuildViewModel(user));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(ProfileSettingsViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Index", "Login");
            }

            if (string.IsNullOrWhiteSpace(model.FirstName) || string.IsNullOrWhiteSpace(model.LastName))
            {
                ModelState.AddModelError(string.Empty, "Ad ve soyad alanları boş bırakılamaz.");
                model.UserName = user.UserName;
                model.Email = user.Email;
                model.CurrentImageUrl = user.ImageUrl;
                return View("ProfileSettings", model);
            }

            user.Name = model.FirstName.Trim();
            user.Surname = model.LastName.Trim();

            if (model.ProfileImage != null && model.ProfileImage.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(model.ProfileImage.FileName).ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(nameof(model.ProfileImage), "Yalnızca JPG, JPEG, PNG veya WEBP formatında fotoğraf yükleyebilirsiniz.");
                    model.UserName = user.UserName;
                    model.Email = user.Email;
                    model.CurrentImageUrl = user.ImageUrl;
                    return View("ProfileSettings", model);
                }

                var uploadFolder = Path.Combine(_environment.WebRootPath, "images", "profiles");
                Directory.CreateDirectory(uploadFolder);

                var fileName = $"{user.Id}_{Guid.NewGuid():N}{extension}";
                var filePath = Path.Combine(uploadFolder, fileName);

                await using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfileImage.CopyToAsync(stream);
                }

                user.ImageUrl = $"/images/profiles/{fileName}";
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["ProfileSuccess"] = "Profil bilgileriniz güncellendi.";
                return RedirectToAction(nameof(ProfileSettings));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            model.UserName = user.UserName;
            model.Email = user.Email;
            model.CurrentImageUrl = user.ImageUrl;
            return View("ProfileSettings", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ProfileSettingsViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Index", "Login");
            }

            if (string.IsNullOrWhiteSpace(model.CurrentPassword) ||
                string.IsNullOrWhiteSpace(model.NewPassword) ||
                string.IsNullOrWhiteSpace(model.ConfirmPassword))
            {
                ModelState.AddModelError(string.Empty, "Şifre değiştirmek için mevcut şifre, yeni şifre ve şifre tekrarı alanlarını doldurun.");
                return View("ProfileSettings", BuildViewModel(user));
            }

            if (model.NewPassword != model.ConfirmPassword)
            {
                ModelState.AddModelError(nameof(model.ConfirmPassword), "Yeni şifreler birbiriyle uyuşmuyor.");
                var vm = BuildViewModel(user);
                vm.CurrentPassword = model.CurrentPassword;
                return View("ProfileSettings", vm);
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["PasswordSuccess"] = "Şifreniz başarıyla değiştirildi.";
                return RedirectToAction(nameof(ProfileSettings));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            var errorVm = BuildViewModel(user);
            errorVm.CurrentPassword = model.CurrentPassword;
            return View("ProfileSettings", errorVm);
        }
    }
}