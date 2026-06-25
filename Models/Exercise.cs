using SQLite;

namespace Fitness_App.Models
{
    [Table("Exercises")]
    public class Exercise
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Name { get; set; }

        public int Series { get; set; } 
        public string Reps { get; set; } 
        public int BreakSeconds { get; set; } 
        public int CaloriesBurned { get; set; } 

        public int CompletedSeries { get; set; } = 0;
        public DateTime DateCompleted { get; set; }
        public int UserId { get; set; }
    }
}

