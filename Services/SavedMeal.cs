using SQLite;

namespace Fitness_App.Models
{

    [Table("Meals")]
    public class SavedMeal
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int UserId { get; set; }

        public string Name { get; set; }

        public DateTime Date { get; set; }
       
        public double TotalCalories { get; set; }
        public double TotalProteins { get; set; }
        public double TotalFats { get; set; }
        public double TotalCarbohydrates { get; set; }
    }
}
