namespace Fitness_App.Models
{
    public class MealItem
    {
        public Food Food { get; set; }
        public double Quantity { get; set; }

        public MealItem(Food food, double quantity)
        {
            Food = food;
            Quantity = quantity;
        }

        public double GetTotalCalories() => Food.GetCalories(Quantity);
        public double GetTotalProteins() => Food.GetProteins(Quantity);
        public double GetTotalFats() => Food.GetFats(Quantity);
        public double GetTotalCarbohydrates() => Food.GetCarbohydrates(Quantity);
    }
}
