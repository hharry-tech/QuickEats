using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace quickeats.Models
{
    public class Restaurant
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Location { get; set; }

        [Required]
        public string Category { get; set; }

        public string? ImagePath { get; set; }

        [NotMapped]
        public IFormFile? Image { get; set; }

        public string? Description { get; set; }

        // Add default password
        [NotMapped]
        public string Password { get; set; } = "rtb902a03";
        [NotMapped]
        public double Rating { get; set; } = 4.5;

        [NotMapped]
        public decimal Price { get; set; } = 10;
    }
}
