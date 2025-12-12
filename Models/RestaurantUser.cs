using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace quickeats.Models
{
    public class RestaurantUser
    {
        public int Id { get; set; }

        [Required]
        public string RestaurantName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; } // store hashed password

        public ICollection<MenuItem> MenuItems { get; set; }
        public ICollection<RestaurantGallery> Gallery { get; set; }
    }
}
