using IdentityEmail.Entities;
using IdentityEmail.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IdentityEmail.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        public RegisterController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(UserRegisterViewModal userRegisterViewModal)
        {
            AppUser appUser = new AppUser()
            { 
                Name = userRegisterViewModal.Name,
                Surname = userRegisterViewModal.Surname,
                Email = userRegisterViewModal.Email,
                UserName = userRegisterViewModal.Username
            };

            var result = await _userManager.CreateAsync(appUser,userRegisterViewModal.Password);
            if(result.Succeeded)
            {
                return RedirectToAction("SignIn", "Login");
            }
            return View();

        }
    }
}
