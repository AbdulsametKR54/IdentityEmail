using System.ComponentModel.DataAnnotations;

namespace IdentityEmail.Models
{
    public class UserLoginViewModel
    {
        [Required(ErrorMessage = "Kullanıcı adı veya e-posta zorunludur.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
