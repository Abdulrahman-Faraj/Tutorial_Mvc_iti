using Microsoft.AspNetCore.Identity;

namespace Assigmnet_Mvc_iti.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? Address { get; set; }
    }
}
