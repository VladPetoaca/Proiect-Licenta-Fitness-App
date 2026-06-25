namespace Fitness_App.Services
{
    public static class CalorieManager
    {
        private static double _dailyCalorieGoal = 2000;
        private static double _caloriesConsumed = 0;
        private static double _caloriesBurned = 0;

        private static DailyProgressService? _progressService;
        private static int _currentUserId = 0;

        public static event EventHandler? OnCaloriesChanged;

        public static async Task InitializeForUserAsync(int userId)
        {
            _currentUserId = userId;
            _progressService = new DailyProgressService();
            await _progressService.InitializeAsync();

            var progress = await _progressService.GetTodayAsync(userId);
            if (progress != null)
            {
                _caloriesConsumed = progress.CaloriesConsumed;
                _caloriesBurned = progress.CaloriesBurned;
            }
            else
            {
                _caloriesConsumed = 0;
                _caloriesBurned = 0;
            }

            OnCaloriesChanged?.Invoke(null, EventArgs.Empty);
        }


        public static double DailyCalorieGoal
        {
            get => _dailyCalorieGoal;
            set
            {
                _dailyCalorieGoal = value;
                OnCaloriesChanged?.Invoke(null, EventArgs.Empty);
            }
        }

        public static double CaloriesConsumed
        {
            get => _caloriesConsumed;
            set
            {
                _caloriesConsumed = value;
                OnCaloriesChanged?.Invoke(null, EventArgs.Empty);
                _ = AutoSaveAsync();
            }
        }

        public static double CaloriesBurned
        {
            get => _caloriesBurned;
            set
            {
                _caloriesBurned = value;
                OnCaloriesChanged?.Invoke(null, EventArgs.Empty);
                _ = AutoSaveAsync();
            }
        }

        public static double NetCalories => _caloriesConsumed - _caloriesBurned;
        public static double CaloriesRemaining => _dailyCalorieGoal - NetCalories;
        public static double ProgressPercentage => _dailyCalorieGoal > 0
            ? NetCalories / _dailyCalorieGoal
            : 0;

        public static void AddConsumedCalories(double calories) => CaloriesConsumed += calories;
        public static void AddBurnedCalories(double calories) => CaloriesBurned += calories;

        public static void Reset()
        {
            _caloriesConsumed = 0;
            _caloriesBurned = 0;
            OnCaloriesChanged?.Invoke(null, EventArgs.Empty);
            _ = AutoSaveAsync();
        }

        private static async Task AutoSaveAsync()
        {
            if (_progressService == null || _currentUserId == 0) return;
            try
            {
                await _progressService.SaveTodayAsync(
                    _currentUserId,
                    _caloriesConsumed,
                    _caloriesBurned);
            }
            catch { }
        }
    }
}