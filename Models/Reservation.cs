using System;
using System.ComponentModel.DataAnnotations;

namespace quickeats.Models
{
    public class Reservation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required, DataType(DataType.Time)]
        public TimeSpan Time { get; set; }

        [Required]
        public int People { get; set; }

        [Required]
        public string Restaurant { get; set; }
    }
}
