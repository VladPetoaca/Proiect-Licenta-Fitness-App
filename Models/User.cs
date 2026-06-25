using SQLite;

namespace Fitness_App.Models
{
    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique, NotNull]
        public string Email { get; set; }

        [NotNull]
        public string Password { get; set; }

        public string FullName { get; set; }

        public DateTime CreatedDate { get; set; }

        public int DailyCalorieGoal { get; set; } = 2000;
    }
}