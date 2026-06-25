using Fitness_App.Services;

namespace Fitness_App.Views
{
    public partial class HomePage : ContentPage
    {
        private static readonly double[] ActivitateFactori =
        {
            1.2,    
            1.375,  
            1.55,   
            1.725,  
            1.9     
        };

        private const int DailyExerciseGoal = 5;

        private bool _calculatorVisible = false;
        private readonly UserService _userService = new();
        private readonly ExerciseHistoryService _exerciseHistoryService = new();

        public HomePage()
        {
            InitializeComponent();
            ActivitatePicker.SelectedIndex = 2;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            CalorieManager.OnCaloriesChanged += OnCaloriesChanged;

            if (UserService.CurrentUser != null)
            {
                CalorieManager.DailyCalorieGoal = UserService.CurrentUser.DailyCalorieGoal;
                await CalorieManager.InitializeForUserAsync(UserService.CurrentUser.Id);
            }

            UpdateCalorieDisplay();

            await UpdateExerciseDisplayAsync();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            CalorieManager.OnCaloriesChanged -= OnCaloriesChanged;
        }

        private void OnCaloriesChanged(object? sender, EventArgs e) => UpdateCalorieDisplay();


        private void UpdateCalorieDisplay()
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                var consumed = CalorieManager.CaloriesConsumed;
                var burned = CalorieManager.CaloriesBurned;
                var net = CalorieManager.NetCalories;
                var remaining = CalorieManager.CaloriesRemaining;
                var progress = CalorieManager.ProgressPercentage;

                CaloriesConsumedLabel.Text = $"{consumed:F0} kcal";
                CaloriesBurnedLabel.Text = $"{burned:F0} kcal";
                NetCaloriesLabel.Text = $"Calorii nete: {net:F0} kcal";

                if (remaining <= 0)
                {
                    CaloriesRemainingLabel.TextColor = Colors.Red;
                    CaloriesRemainingLabel.Text = $"⚠️ Ai depășit cu {Math.Abs(remaining):F1} kcal!";
                }
                else
                {
                    CaloriesRemainingLabel.TextColor = remaining < 200 ? Colors.Orange : Colors.Green;
                    CaloriesRemainingLabel.Text = $"Calorii rămase: {remaining:F1} kcal";
                }

                CaloriesProgressBar.Progress = Math.Min(Math.Max(progress, 0), 1.0);
                ProgressPercentageLabel.Text = $"Progres: {progress * 100:F1}%";
            });
        }


        private async Task UpdateExerciseDisplayAsync()
        {
            await _exerciseHistoryService.InitializeAsync();

            int userId = UserService.CurrentUser?.Id ?? 0;
            int done = await _exerciseHistoryService.GetTodayDistinctCountAsync(userId);
            int left = Math.Max(0, DailyExerciseGoal - done);
            double progress = Math.Min((double)done / DailyExerciseGoal, 1.0);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                ExercisesProgressBar.Progress = progress;
                ExercisesDoneLabel.Text = $"Completate: {done} / {DailyExerciseGoal}";
                ExercisesLeftLabel.Text = $"Rămase: {left}";

                ExercisesStatusLabel.Text = done == 0
                    ? "Nu ai completat niciun exercițiu azi."
                    : done >= DailyExerciseGoal
                        ? "✅ Obiectiv zilnic atins! Felicitări!"
                        : $"Continuă! Mai ai {left} exercițiu{(left == 1 ? "" : "i")} de completat.";

                ExercisesStatusLabel.TextColor = done >= DailyExerciseGoal
                    ? Colors.Green
                    : Colors.Gray;
            });
        }


        private void OnToggleCalculatorClicked(object sender, EventArgs e)
        {
            _calculatorVisible = !_calculatorVisible;
            CalculatorContent.IsVisible = _calculatorVisible;
            ToggleCalculatorButton.Text = _calculatorVisible ? "▲ Închide" : "▼ Deschide";
        }

        private void OnGenChanged(object sender, CheckedChangedEventArgs e)
            => RezultateFrame.IsVisible = false;

        private void OnCalculatorInputChanged(object sender, EventArgs e)
            => RezultateFrame.IsVisible = false;

        private void OnCalculeazaClicked(object sender, EventArgs e)
        {
            if (!double.TryParse(VarstaEntry.Text, out double varsta) || varsta < 15 || varsta > 100)
            { DisplayAlert("Eroare", "Introdu o vârstă validă (15–100 ani).", "OK"); return; }

            if (!double.TryParse(InaltimeEntry.Text, out double inaltime) || inaltime < 100 || inaltime > 250)
            { DisplayAlert("Eroare", "Introdu o înălțime validă (100–250 cm).", "OK"); return; }

            if (!double.TryParse(GreutateActualaEntry.Text, out double grActuala) || grActuala < 30 || grActuala > 300)
            { DisplayAlert("Eroare", "Introdu o greutate actuală validă (30–300 kg).", "OK"); return; }

            if (!double.TryParse(GreutateDoritaEntry.Text, out double grDorita) || grDorita < 30 || grDorita > 300)
            { DisplayAlert("Eroare", "Introdu o greutate dorită validă (30–300 kg).", "OK"); return; }

            int activitateIndex = ActivitatePicker.SelectedIndex < 0 ? 2 : ActivitatePicker.SelectedIndex;
            double factor = ActivitateFactori[activitateIndex];
            bool esteMasculin = RadioMasculin.IsChecked;
            double greutateMedie = (grActuala + grDorita) / 2.0;

            double bmr = esteMasculin
                ? (10 * greutateMedie) + (6.25 * inaltime) - (5 * varsta) + 5
                : (10 * greutateMedie) + (6.25 * inaltime) - (5 * varsta) - 161;

            double tdee = bmr * factor;
            double calSlabire = tdee - 500;
            double calMentinere = tdee;
            double calMasa = tdee + 300;
            double bmi = grActuala / Math.Pow(inaltime / 100.0, 2);

            BmrLabel.Text = $"{bmr:F0} kcal";
            TdeeLabel.Text = $"{tdee:F0} kcal";
            GreutateMedieLabel.Text = $"{greutateMedie:F1} kg";
            CalSlabireLabel.Text = $"{calSlabire:F0}";
            CalMentinereLabel.Text = $"{calMentinere:F0}";
            CalMasaLabel.Text = $"{calMasa:F0}";
            BmiLabel.Text = $"{bmi:F1}";
            BmiLabel.TextColor = GetBmiColor(bmi);
            BmiStatusLabel.Text = GetBmiStatus(bmi);

            AplicaObiectivButton.IsVisible = tdee > 1000 && tdee < 5000;
            AplicaObiectivButton.CommandParameter = calMentinere.ToString("F0");
            RezultateFrame.IsVisible = true;
        }

        private async void OnAplicaObiectivClicked(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn?.CommandParameter is string valStr && int.TryParse(valStr, out int nouObiectiv))
            {
                CalorieManager.DailyCalorieGoal = nouObiectiv;

                bool saved = await _userService.UpdateCalorieGoalAsync(nouObiectiv);

                await DisplayAlert(
                    saved ? "✅ Obiectiv actualizat" : "⚠️ Atenție",
                    saved
                        ? $"Obiectivul tău caloric zilnic a fost setat la {nouObiectiv} kcal și salvat."
                        : $"Obiectivul a fost setat la {nouObiectiv} kcal, dar nu a putut fi salvat permanent.",
                    "OK");
            }
        }


        private static string GetBmiStatus(double bmi) => bmi switch
        {
            < 18.5 => "Subponderal",
            < 25.0 => "Greutate normală ✅",
            < 30.0 => "Supraponderal",
            < 35.0 => "Obezitate grad I",
            _ => "Obezitate grad II+"
        };

        private static Color GetBmiColor(double bmi) => bmi switch
        {
            < 18.5 => Colors.CornflowerBlue,
            < 25.0 => Colors.Green,
            < 30.0 => Colors.Orange,
            _ => Colors.Red
        };
    }
}