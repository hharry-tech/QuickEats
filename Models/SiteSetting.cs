using System.ComponentModel.DataAnnotations;

namespace quickeats.Models
{
    public class SiteSetting
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string SiteName { get; set; }

        [Required, EmailAddress]
        public string ContactEmail { get; set; }

        [Required]
        public string ContactPhone { get; set; }

        public string Address { get; set; }

        public string FooterText { get; set; }
    }
}
