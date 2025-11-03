using Microsoft.AspNetCore.Identity;

namespace authapp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
         public string Course { get; set; } = string.Empty;
         public string Gender { get; set; } = string.Empty; 
 
    }
}
