using Microsoft.AspNetCore.Identity;
namespace WebApplication2.Models
{
    public class User : IdentityUser
    {
        public string? Role { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string FullName => FirstName + " " + LastName;
    }
}