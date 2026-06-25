namespace Fitness_App.Models
{
    public class Food
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Calories { get; set; }
        public double Proteins { get; set; }
        public double Fats { get; set; }
        public double Carbohydrates { get; set; }
        public double Quantity { get; set; }
        public double GetCalories(double quantity)
        {
            return (Calories / 100) * quantity;
        }

        public double GetProteins(double quantity)
        {
            return (Proteins / 100) * quantity;
        }

        public double GetFats(double quantity)
        {
            return (Fats / 100) * quantity;
        }

        public double GetCarbohydrates(double quantity)
        {
            return (Carbohydrates / 100) * quantity;
        }
    }
}
