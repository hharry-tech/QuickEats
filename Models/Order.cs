using System;
using System.ComponentModel.DataAnnotations;

namespace quickeats.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;

        public int DishId { get; set; }
        public string DishName { get; set; } = string.Empty;
        public decimal DishPrice { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string PaymentMethod { get; set; } = string.Empty;

        public decimal TotalPrice { get; set; } // original
        public decimal TotalAmount { get; set; } // used in Rider earnings

        public DateTime OrderDate { get; set; }

        // Rider fields
        public int? RiderId { get; set; } // nullable until assigned
        public string? Status { get; set; } // "Active", "Completed", "Pending"
        public DateTime? DeliveredAt { get; set; } // when completed
    }
}
