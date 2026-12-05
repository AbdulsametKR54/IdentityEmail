using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace IdentityEmail.Models
{
    public class UserRegisterViewModal
    {
        [Required(ErrorMessage = "Ad zorunludur.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Soyad zorunludur.")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
