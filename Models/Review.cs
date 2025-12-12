using System;
using System.ComponentModel.DataAnnotations;

namespace quickeats.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public int RestaurantId { get; set; }  // Link to restaurant

        [Required]
        public string Name { get; set; }       // Reviewer's name

        [Required]
        public string Message { get; set; }    // Review text

        public string? ImagePath { get; set; } // Optional uploaded image

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
