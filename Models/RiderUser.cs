using System.ComponentModel.DataAnnotations;

namespace quickeats.Models
{
    public class RiderUser
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string VehicleType { get; set; } = string.Empty;

        [Required]
        public string VehicleNumber { get; set; } = string.Empty;

        public string Status { get; set; } = "Active";

        public int TotalDeliveries { get; set; } = 0;
        public decimal TotalEarnings { get; set; } = 0;
    }
}
