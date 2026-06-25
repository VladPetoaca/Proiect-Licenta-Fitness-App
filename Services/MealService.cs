using Fitness_App.Models;
using SQLite;

namespace Fitness_App.Services
{
    public class MealService
    {
        private readonly SQLiteAsyncConnection _db;
        private const string DatabasePath = "fitness_app.db";

        public MealService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, DatabasePath);
            _db = new SQLiteAsyncConnection(dbPath);
        }

        public async Task InitializeAsync()
        {
            await _db.CreateTableAsync<SavedMeal>();
            await _db.CreateTableAsync<SavedMealItem>();
        }

       
        public async Task<int> SaveMealAsync(Meal meal, int userId)
        {
            if (meal == null || meal.Foods.Count == 0)
                return 0;

            try
            {
                var savedMeal = new SavedMeal
                {
                    UserId = userId,
                    Name = string.IsNullOrWhiteSpace(meal.Name) ? "Masă" : meal.Name,
                    Date = meal.Date == default ? DateTime.Now : meal.Date,
                    TotalCalories = meal.GetTotalCalories(),
                    TotalProteins = meal.GetTotalProteins(),
                    TotalFats = meal.GetTotalFats(),
                    TotalCarbohydrates = meal.GetTotalCarbohydrates()
                };

                await _db.InsertAsync(savedMeal);

                var items = meal.Foods.Select(f => new SavedMealItem
                {
                    MealId = savedMeal.Id,
                    FoodName = f.Food.Name,
                    Quantity = f.Quantity,
                    Calories = f.Food.Calories,
                    Proteins = f.Food.Proteins,
                    Fats = f.Food.Fats,
                    Carbohydrates = f.Food.Carbohydrates
                }).ToList();

                await _db.InsertAllAsync(items);

                return savedMeal.Id;
            }
            catch
            {
                return 0;
            }
        }

       
        public async Task<List<SavedMeal>> GetMealsAsync(int userId)
        {
            return await _db.Table<SavedMeal>()
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }

        public async Task<List<SavedMeal>> GetMealsByDateAsync(int userId, DateTime date)
        {
            var start = date.Date;
            var end = start.AddDays(1);
            return await _db.Table<SavedMeal>()
                .Where(m => m.UserId == userId && m.Date >= start && m.Date < end)
                .OrderByDescending(m => m.Date)
                .ToListAsync();
        }

        public async Task<List<SavedMealItem>> GetMealItemsAsync(int mealId)
        {
            return await _db.Table<SavedMealItem>()
                .Where(i => i.MealId == mealId)
                .ToListAsync();
        }

        public async Task<double> GetTotalCaloriesForDateAsync(int userId, DateTime date)
        {
            var meals = await GetMealsByDateAsync(userId, date);
            return meals.Sum(m => m.TotalCalories);
        }

        public async Task<bool> DeleteMealAsync(int mealId)
        {
            try
            {
                await _db.Table<SavedMealItem>().Where(i => i.MealId == mealId).DeleteAsync();
                await _db.Table<SavedMeal>().Where(m => m.Id == mealId).DeleteAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
