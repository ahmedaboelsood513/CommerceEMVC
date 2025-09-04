using Microsoft.AspNetCore.Identity;

namespace CommerceEMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string ?FullName { get; set; }
    }
}
