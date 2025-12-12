using System;
using System.ComponentModel.DataAnnotations;

namespace quickeats.Models
{
    public class AskQuestion
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Contact number is required")]
        public string ContactNumber { get; set; }

        [Required(ErrorMessage = "Message is required")]
        public string Message { get; set; }

        // NEW FIELD to store date/time
        public DateTime SubmittedAt { get; set; } = DateTime.Now;
    }
}
