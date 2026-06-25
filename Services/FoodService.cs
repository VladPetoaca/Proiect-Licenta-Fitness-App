using Fitness_App.Models;
using SQLite;

namespace Fitness_App.Services
{
    public class FoodService
    {
        private SQLiteAsyncConnection _db;
        private const string DatabasePath = "fitness_app.db";

        public FoodService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, DatabasePath);
            _db = new SQLiteAsyncConnection(dbPath);
        }

        public async Task InitializeAsync()
        {
            await _db.CreateTableAsync<Food>();
            await InitializeDefaultFoods();
        }

        private async Task InitializeDefaultFoods()
        {
            var count = await _db.Table<Food>().CountAsync();
            if (count > 0) return;

            var foods = new List<Food>
            {
                new Food { Name = "Ouă întregi", Calories = 143, Proteins = 13, Fats = 10, Carbohydrates = 1.1 },
                new Food { Name = "Piept de pui", Calories = 165, Proteins = 31, Fats = 3.6, Carbohydrates = 0 },
                new Food { Name = "Carne de vită slabă", Calories = 217, Proteins = 26, Fats = 12, Carbohydrates = 0 },
                new Food { Name = "Carne de porc slabă", Calories = 242, Proteins = 27, Fats = 14, Carbohydrates = 0 },
                new Food { Name = "Curcan", Calories = 135, Proteins = 30, Fats = 1, Carbohydrates = 0 },
                new Food { Name = "Somon", Calories = 208, Proteins = 20, Fats = 13, Carbohydrates = 0 },
                new Food { Name = "Ton", Calories = 132, Proteins = 29, Fats = 1, Carbohydrates = 0 },

                new Food { Name = "Lapte integral", Calories = 61, Proteins = 3.2, Fats = 3.3, Carbohydrates = 4.8 },
                new Food { Name = "Lapte degresat", Calories = 34, Proteins = 3.4, Fats = 0.1, Carbohydrates = 5 },
                new Food { Name = "Iaurt grecesc", Calories = 97, Proteins = 9, Fats = 5, Carbohydrates = 3.9 },
                new Food { Name = "Brânză cottage", Calories = 98, Proteins = 11, Fats = 4.3, Carbohydrates = 3.4 },
                new Food { Name = "Mozzarella", Calories = 280, Proteins = 28, Fats = 17, Carbohydrates = 3 },
                new Food { Name = "Cheddar", Calories = 403, Proteins = 25, Fats = 33, Carbohydrates = 1.3 },

                new Food { Name = "Ovăz", Calories = 389, Proteins = 17, Fats = 7, Carbohydrates = 66 },
                new Food { Name = "Orez alb", Calories = 130, Proteins = 2.7, Fats = 0.3, Carbohydrates = 28 },
                new Food { Name = "Orez brun", Calories = 111, Proteins = 2.6, Fats = 0.9, Carbohydrates = 23 },
                new Food { Name = "Paste integrale", Calories = 124, Proteins = 5, Fats = 1.1, Carbohydrates = 26 },
                new Food { Name = "Pâine integrală", Calories = 247, Proteins = 13, Fats = 4.2, Carbohydrates = 41 },

                new Food { Name = "Cartof", Calories = 77, Proteins = 2, Fats = 0.1, Carbohydrates = 17 },
                new Food { Name = "Cartof dulce", Calories = 86, Proteins = 1.6, Fats = 0.1, Carbohydrates = 20 },
                new Food { Name = "Broccoli", Calories = 35, Proteins = 2.8, Fats = 0.4, Carbohydrates = 7 },
                new Food { Name = "Spanac", Calories = 23, Proteins = 2.9, Fats = 0.4, Carbohydrates = 3.6 },
                new Food { Name = "Morcov", Calories = 41, Proteins = 0.9, Fats = 0.2, Carbohydrates = 10 },
                new Food { Name = "Castravete", Calories = 15, Proteins = 0.7, Fats = 0.1, Carbohydrates = 3.6 },
                new Food { Name = "Roșii", Calories = 18, Proteins = 0.9, Fats = 0.2, Carbohydrates = 3.9 },

                new Food { Name = "Banană", Calories = 89, Proteins = 1.1, Fats = 0.3, Carbohydrates = 23 },
                new Food { Name = "Măr", Calories = 52, Proteins = 0.3, Fats = 0.2, Carbohydrates = 14 },
                new Food { Name = "Avocado", Calories = 160, Proteins = 2, Fats = 15, Carbohydrates = 9 },

                new Food { Name = "Migdale", Calories = 579, Proteins = 21, Fats = 50, Carbohydrates = 22 },
                new Food { Name = "Nuci", Calories = 654, Proteins = 15, Fats = 65, Carbohydrates = 14 },
                new Food { Name = "Unt de arahide", Calories = 588, Proteins = 25, Fats = 50, Carbohydrates = 20 },
                new Food { Name = "Semințe de chia", Calories = 486, Proteins = 17, Fats = 31, Carbohydrates = 42 },
                new Food { Name = "Semințe de dovleac", Calories = 559, Proteins = 30, Fats = 49, Carbohydrates = 11 },

                new Food { Name = "Fasole boabe", Calories = 127, Proteins = 8.7, Fats = 0.5, Carbohydrates = 23 },
                new Food { Name = "Linte", Calories = 116, Proteins = 9, Fats = 0.4, Carbohydrates = 20 },
                new Food { Name = "Năut", Calories = 164, Proteins = 9, Fats = 2.6, Carbohydrates = 27 },
                new Food { Name = "Tofu", Calories = 76, Proteins = 8, Fats = 4.8, Carbohydrates = 1.9 },

                new Food { Name = "Ulei de măsline", Calories = 884, Proteins = 0, Fats = 100, Carbohydrates = 0 },
                new Food { Name = "Unt", Calories = 717, Proteins = 0.9, Fats = 81, Carbohydrates = 0.1 }
            };

            foreach (var food in foods)
            {
                await _db.InsertAsync(food);
            }
        }

        public async Task<List<Food>> GetAllFoodsAsync()
        {
            return await _db.Table<Food>().ToListAsync();
        }

        public async Task<Food> GetFoodByIdAsync(int id)
        {
            return await _db.Table<Food>().Where(f => f.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<Food>> SearchFoodsAsync(string query)
        {
            return await _db.Table<Food>()
                .Where(f => f.Name.ToLower().Contains(query.ToLower()))
                .ToListAsync();
        }

        public async Task AddFoodAsync(Food food)
        {
            await _db.InsertAsync(food);
        }
    }
}
