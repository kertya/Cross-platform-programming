using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace EduTrack.Web.Mvc.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(500)]
        public string FullName { get; set; } = string.Empty;
    }
}