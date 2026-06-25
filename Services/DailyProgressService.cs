using SQLite;

namespace Fitness_App.Services
{
    [Table("DailyProgress")]
    public class DailyProgress
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int UserId { get; set; }

        public DateTime Date { get; set; }

        public double CaloriesConsumed { get; set; }
        public double CaloriesBurned { get; set; }
    }

    public class DailyProgressService
    {
        private readonly SQLiteAsyncConnection _db;
        private const string DatabasePath = "fitness_app.db";

        public DailyProgressService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, DatabasePath);
            _db = new SQLiteAsyncConnection(dbPath);
        }

        public async Task InitializeAsync()
        {
            await _db.CreateTableAsync<DailyProgress>();
        }

        public async Task<DailyProgress?> GetTodayAsync(int userId)
        {
            var today = DateTime.Now.Date;
            return await _db.Table<DailyProgress>()
                .Where(p => p.UserId == userId && p.Date == today)
                .FirstOrDefaultAsync();
        }

        public async Task SaveTodayAsync(int userId, double caloriesConsumed, double caloriesBurned)
        {
            var today = DateTime.Now.Date;
            var existing = await _db.Table<DailyProgress>()
                .Where(p => p.UserId == userId && p.Date == today)
                .FirstOrDefaultAsync();

            if (existing != null)
            {
                existing.CaloriesConsumed = caloriesConsumed;
                existing.CaloriesBurned = caloriesBurned;
                await _db.UpdateAsync(existing);
            }
            else
            {
                await _db.InsertAsync(new DailyProgress
                {
                    UserId = userId,
                    Date = today,
                    CaloriesConsumed = caloriesConsumed,
                    CaloriesBurned = caloriesBurned
                });
            }
        }
    }
}
