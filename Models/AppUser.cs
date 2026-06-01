using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Sim3.Models
{
    public class AppUser : IdentityUser
    {
        [Required (ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Surname is required")]
        [StringLength(100, ErrorMessage = "Surname cannot be longer than 100 characters")]
        public string? Surname { get; set; }
    }
}
