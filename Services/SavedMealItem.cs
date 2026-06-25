using SQLite;

namespace Fitness_App.Models
{

    [Table("MealItems")]
    public class SavedMealItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int MealId { get; set; }

        public string FoodName { get; set; }
        public double Quantity { get; set; }      
        public double Calories { get; set; }
        public double Proteins { get; set; }
        public double Fats { get; set; }
        public double Carbohydrates { get; set; }
    }
}
