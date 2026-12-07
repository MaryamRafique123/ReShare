
using Microsoft.AspNetCore.Identity;

namespace ReShare.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Custom property added to the default Identity user
        public string FullName { get; set; } = "";
    }
}
