using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Services.Description;

namespace SocialMediaAnalyticsDB.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public virtual ICollection<Post> Posts { get; set; }
    }
}