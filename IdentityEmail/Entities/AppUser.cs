using Microsoft.AspNetCore.Identity;

namespace IdentityEmail.Entities
{

    // Identity User class is a built-in class provided by ASP.NET Core Identity that represents a user in the identity system. It includes properties such as Id, UserName, Email, PasswordHash, etc. By inheriting from IdentityUser, we can extend the user model to include additional properties specific to our application.
    public class AppUser:IdentityUser
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string? ImageUrl { get; set; }
        public string? Description { get; set; }
        public int? ValidCode { get; set; }
        public DateTime? ValidCodeSentAt { get; set; }
    }
}
