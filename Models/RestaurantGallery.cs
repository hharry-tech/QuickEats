using System.ComponentModel.DataAnnotations.Schema;

namespace quickeats.Models
{
    public class RestaurantGallery
    {
        public int Id { get; set; }
        public string ImagePath { get; set; }

        [ForeignKey("RestaurantUser")]
        public int RestaurantUserId { get; set; }
        public RestaurantUser RestaurantUser { get; set; }
    }
}
