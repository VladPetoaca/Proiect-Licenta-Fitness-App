namespace Fitness_App.Models
{
    public class CompletedExercise
    {
        public Exercise Exercise { get; set; }
        public int SeriesCompleted { get; set; }
        public DateTime DateCompleted { get; set; }

        public CompletedExercise(Exercise exercise, int seriesCompleted)
        {
            Exercise = exercise;
            SeriesCompleted = seriesCompleted;
            DateCompleted = DateTime.Now;
        }

        public double GetTotalCaloriesBurned() => Exercise.CaloriesBurned * SeriesCompleted;
    }
}
