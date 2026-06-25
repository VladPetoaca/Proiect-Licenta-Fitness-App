using SQLite;

namespace Fitness_App.Services
{
    
    [Table("ExerciseHistory")]
    public class ExerciseHistoryEntry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int UserId { get; set; }

        public int ExerciseId { get; set; }
        public string ExerciseName { get; set; } = "";
        public int SeriesCompleted { get; set; }
        public double CaloriesBurned { get; set; }
        public DateTime DateCompleted { get; set; }
    }

    public class ExerciseHistoryService
    {
        private readonly SQLiteAsyncConnection _db;
        private const string DatabasePath = "fitness_app.db";

        public ExerciseHistoryService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, DatabasePath);
            _db = new SQLiteAsyncConnection(dbPath);
        }

        public async Task InitializeAsync()
        {
            await _db.CreateTableAsync<ExerciseHistoryEntry>();
        }

        public async Task LogAsync(int userId, int exerciseId, string exerciseName,
                                   int seriesCompleted, double caloriesBurned)
        {
            await _db.InsertAsync(new ExerciseHistoryEntry
            {
                UserId = userId,
                ExerciseId = exerciseId,
                ExerciseName = exerciseName,
                SeriesCompleted = seriesCompleted,
                CaloriesBurned = caloriesBurned,
                DateCompleted = DateTime.Now
            });
        }

        public async Task<List<ExerciseHistoryEntry>> GetTodayAsync(int userId)
        {
            var today = DateTime.Now.Date;
            var tomorrow = today.AddDays(1);
            return await _db.Table<ExerciseHistoryEntry>()
                .Where(e => e.UserId == userId
                         && e.DateCompleted >= today
                         && e.DateCompleted < tomorrow)
                .OrderByDescending(e => e.DateCompleted)
                .ToListAsync();
        }

        public async Task<double> GetTodayCaloriesBurnedAsync(int userId)
        {
            var entries = await GetTodayAsync(userId);
            return entries.Sum(e => e.CaloriesBurned);
        }

        public async Task<int> GetTodayDistinctCountAsync(int userId)
        {
            var entries = await GetTodayAsync(userId);
            return entries.Select(e => e.ExerciseId).Distinct().Count();
        }
    }
}
