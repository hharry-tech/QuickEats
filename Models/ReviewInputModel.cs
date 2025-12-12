using System.ComponentModel.DataAnnotations;

namespace quickeats.Models
{
    public class ReviewInputModel
    {
        [Required]
        public int RestaurantId { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        public string Comment { get; set; }
    }

    public class ReviewAllInputModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Message { get; set; }
    }

    public class ReviewRestaurantInputModel
    {
        [Required]
        public int RestaurantId { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        public string Comment { get; set; }

        public int Rating { get; set; }  // optional, add validation if needed
    }
}
