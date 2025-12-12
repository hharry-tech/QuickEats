using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace quickeats.Models
{
    public class MenuItem
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        [ForeignKey("RestaurantUser")]
        public int RestaurantUserId { get; set; }
        public RestaurantUser RestaurantUser { get; set; }
    }
}
