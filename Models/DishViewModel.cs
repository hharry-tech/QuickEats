namespace quickeats.Models
{
    public class DishViewModel
    {
        public Dish NewDish { get; set; } = new Dish(); // For form binding
        public IEnumerable<Dish> AllDishes { get; set; } = new List<Dish>(); // For table display
    }
}
