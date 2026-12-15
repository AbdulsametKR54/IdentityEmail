using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace IdentityEmail.Models
{
    public class ProfileSettingsViewModel
    {
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? CurrentImageUrl { get; set; }

        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Profil Fotoğrafı")]
        public IFormFile? ProfileImage { get; set; }

        [Display(Name = "Mevcut Şifre")]
        public string? CurrentPassword { get; set; }

        [Display(Name = "Yeni Şifre")]
        [MinLength(6, ErrorMessage = "Yeni şifre en az 6 karakter olmalıdır.")]
        public string? NewPassword { get; set; }

        [Display(Name = "Yeni Şifre Tekrar")]
        [Compare(nameof(NewPassword), ErrorMessage = "Yeni şifreler birbiriyle uyuşmuyor.")]
        public string? ConfirmPassword { get; set; }
    }
}