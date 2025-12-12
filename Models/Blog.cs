using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace quickeats.Models
{
    public class Blog
    {
        [Key]
        public int BlogId { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public string? ImagePath { get; set; }  // Stored in DB (file path)

        [NotMapped]
        public IFormFile? Image { get; set; }   // Not stored in DB, just used on form

        [Required]
        public string Author { get; set; } = "Admin";  // Default Author

        public DateTime CreatedAt { get; set; } = DateTime.Now; // Default Upload Date
    }
}
