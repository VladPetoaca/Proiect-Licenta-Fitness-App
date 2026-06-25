using Fitness_App.Models;
using SQLite;

namespace Fitness_App.Services
{
    public class ExerciseService
    {
        private SQLiteAsyncConnection _db;
        private const string DatabasePath = "fitness_app.db";

        public ExerciseService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, DatabasePath);
            _db = new SQLiteAsyncConnection(dbPath);
        }

        public async Task InitializeAsync()
        {
            await _db.CreateTableAsync<Exercise>();
            await InitializeDefaultExercises();
        }

        private async Task InitializeDefaultExercises()
        {
            var count = await _db.Table<Exercise>().CountAsync();
            if (count > 0) return;

            var exercises = new List<Exercise>
            {
                new Exercise { Name = "Genuflexiuni (Squats)", Series = 4, Reps = "12-15", BreakSeconds = 60, CaloriesBurned = 80 },
                new Exercise { Name = "Flotări (Push-ups)", Series = 4, Reps = "10-15", BreakSeconds = 45, CaloriesBurned = 60 },
                new Exercise { Name = "Fandări (Lunges)", Series = 3, Reps = "12/picior", BreakSeconds = 45, CaloriesBurned = 70 },
                new Exercise { Name = "Abdomene", Series = 3, Reps = "20", BreakSeconds = 30, CaloriesBurned = 40 },
                new Exercise { Name = "Plank", Series = 3, Reps = "45-60 sec", BreakSeconds = 30, CaloriesBurned = 35 },
                new Exercise { Name = "Burpees", Series = 4, Reps = "12", BreakSeconds = 60, CaloriesBurned = 120 },
                new Exercise { Name = "Mountain Climbers", Series = 3, Reps = "30 sec", BreakSeconds = 30, CaloriesBurned = 65 },
                new Exercise { Name = "Jumping Jacks", Series = 3, Reps = "40", BreakSeconds = 30, CaloriesBurned = 50 },
                new Exercise { Name = "Ridicări bazin (Glute Bridge)", Series = 4, Reps = "15", BreakSeconds = 45, CaloriesBurned = 55 },
                new Exercise { Name = "Tracțiuni asistate", Series = 3, Reps = "8-12", BreakSeconds = 90, CaloriesBurned = 75 },

                new Exercise { Name = "Presă piept (Bench Press)", Series = 4, Reps = "8-12", BreakSeconds = 90, CaloriesBurned = 90 },
                new Exercise { Name = "Împins umeri (Shoulder Press)", Series = 3, Reps = "10-12", BreakSeconds = 60, CaloriesBurned = 70 },
                new Exercise { Name = "Flexii biceps", Series = 3, Reps = "12", BreakSeconds = 45, CaloriesBurned = 45 },
                new Exercise { Name = "Extensii triceps", Series = 3, Reps = "12", BreakSeconds = 45, CaloriesBurned = 45 },
                new Exercise { Name = "Deadlift", Series = 4, Reps = "8-10", BreakSeconds = 90, CaloriesBurned = 140 },
                new Exercise { Name = "Ramat cu gantera", Series = 4, Reps = "10-12", BreakSeconds = 60, CaloriesBurned = 85 },
                new Exercise { Name = "Presă picioare", Series = 4, Reps = "12", BreakSeconds = 90, CaloriesBurned = 110 },
                new Exercise { Name = "Ridicări gambe", Series = 4, Reps = "20", BreakSeconds = 30, CaloriesBurned = 40 },

                new Exercise { Name = "Bicicletă cardio", Series = 1, Reps = "20 min", BreakSeconds = 0, CaloriesBurned = 180 },
                new Exercise { Name = "Bandă alergare", Series = 1, Reps = "20 min", BreakSeconds = 0, CaloriesBurned = 220 },
                new Exercise { Name = "Coardă", Series = 5, Reps = "1 min", BreakSeconds = 30, CaloriesBurned = 150 },
                new Exercise { Name = "Kettlebell Swing", Series = 4, Reps = "15", BreakSeconds = 45, CaloriesBurned = 110 },
                new Exercise { Name = "Russian Twists", Series = 3, Reps = "20", BreakSeconds = 30, CaloriesBurned = 50 },
                new Exercise { Name = "Step-ups", Series = 3, Reps = "15/picior", BreakSeconds = 45, CaloriesBurned = 75 },
                new Exercise { Name = "Box Jumps", Series = 4, Reps = "10", BreakSeconds = 60, CaloriesBurned = 100 }
            };

            foreach (var exercise in exercises)
            {
                await _db.InsertAsync(exercise);
            }
        }

        public async Task<List<Exercise>> GetAllExercisesAsync()
        {
            return await _db.Table<Exercise>().ToListAsync();
        }

        public async Task<Exercise> GetExerciseByIdAsync(int id)
        {
            return await _db.Table<Exercise>().Where(e => e.Id == id).FirstOrDefaultAsync();
        }

        public async Task<List<Exercise>> SearchExercisesAsync(string query)
        {
            return await _db.Table<Exercise>()
                .Where(e => e.Name.ToLower().Contains(query.ToLower()))
                .ToListAsync();
        }

        public async Task AddExerciseAsync(Exercise exercise)
        {
            await _db.InsertAsync(exercise);
        }

        public async Task CompleteExerciseAsync(int exerciseId, int seriesCompleted)
        {
            var exercise = await GetExerciseByIdAsync(exerciseId);
            if (exercise != null)
            {
                exercise.CompletedSeries = seriesCompleted;
                exercise.DateCompleted = DateTime.Now;
                await _db.UpdateAsync(exercise);
            }
        }

        public async Task<List<Exercise>> GetTodayExercisesAsync()
        {
            var today = DateTime.Now.Date;
            var tomorrow = today.AddDays(1);

            var allExercises = await _db.Table<Exercise>().ToListAsync();
            return allExercises
                .Where(e => e.DateCompleted >= today && e.DateCompleted < tomorrow && e.CompletedSeries > 0)
                .ToList();
        }
    }
}
