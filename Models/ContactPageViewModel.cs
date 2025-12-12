using System.Collections.Generic;

namespace quickeats.Models
{
    public class ContactPageViewModel
    {
        public AskQuestion AskQuestion { get; set; } = new AskQuestion();
        public Reservation Reservation { get; set; } = new Reservation();
        public List<Restaurant> Restaurants { get; set; } = new List<Restaurant>();
    }
}
