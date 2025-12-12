using System.Collections.Generic;

namespace quickeats.Models
{
    public class RestaurantMenuViewModel
    {
        public Restaurant Restaurant { get; set; }
        public List<Dish> Dishes { get; set; }

        // Add this:
        public List<Restaurant> FeaturedRestaurants { get; set; }
        public List<Review> Reviews { get; set; }
        public List<Gallery> GalleryImages { get; set; }
    }
}
