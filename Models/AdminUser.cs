using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quickeats.Models
{
    public class AdminUser
    {
        public int Id { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; } // stored in DB

        [NotMapped]
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } // temporary property for login form
    }
}
