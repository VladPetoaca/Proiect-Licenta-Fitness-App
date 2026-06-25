namespace Fitness_App.Models
{
    public class Meal
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public List<MealItem> Foods { get; set; } = new();

        public double GetTotalCalories()
        {
            return Foods.Sum(f => f.GetTotalCalories());
        }

        public double GetTotalProteins()
        {
            return Foods.Sum(f => f.GetTotalProteins());
        }

        public double GetTotalFats()
        {
            return Foods.Sum(f => f.GetTotalFats());
        }

        public double GetTotalCarbohydrates()
        {
            return Foods.Sum(f => f.GetTotalCarbohydrates());
        }
    }
}
