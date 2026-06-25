using Fitness_App.Models;
using Fitness_App.Services;

namespace Fitness_App.Views
{
    public partial class ExercisesPage : ContentPage
    {
        private ExerciseService _exerciseService;

        private readonly ExerciseHistoryService _historyService = new();

        private List<Exercise> _allExercises = new();
        private List<ExerciseHistoryEntry> _todayHistory = new();
        private Dictionary<int, (Slider slider, Label label)> _exerciseControls = new();

        public ExercisesPage()
        {
            InitializeComponent();
            _exerciseService = new ExerciseService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            try
            {
                await _exerciseService.InitializeAsync();
                await _historyService.InitializeAsync();
                await LoadExercisesAsync();
                await LoadTodayHistoryAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Eroare", $"Eroare la încărcare: {ex.Message}", "OK");
            }
        }

        private async Task LoadExercisesAsync()
        {
            try
            {
                _allExercises = await _exerciseService.GetAllExercisesAsync();
                BuildExercisesList(_allExercises);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Eroare", $"Eroare la încărcarea exercițiilor: {ex.Message}", "OK");
            }
        }

        private async Task LoadTodayHistoryAsync()
        {
            try
            {
                int userId = UserService.CurrentUser?.Id ?? 0;
                _todayHistory = await _historyService.GetTodayAsync(userId);
                UpdateCompletedExercisesDisplay();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Eroare", $"Eroare la încărcarea istoricului: {ex.Message}", "OK");
            }
        }

        private void BuildExercisesList(List<Exercise> exercises)
        {
            try
            {
                ExercisesContainer.Children.Clear();
                _exerciseControls.Clear();

                foreach (var exercise in exercises)
                {
                    var exerciseFrame = new Frame
                    {
                        BorderColor = Colors.LightCoral,
                        CornerRadius = 10,
                        Padding = new Thickness(10),
                        HasShadow = true,
                        Margin = new Thickness(0, 5)
                    };

                    var exerciseLayout = new VerticalStackLayout { Spacing = 8 };

                    var nameLabel = new Label
                    {
                        Text = $"💪 {exercise.Name}",
                        FontSize = 16,
                        FontAttributes = FontAttributes.Bold
                    };
                    exerciseLayout.Add(nameLabel);

                    var grid1 = new Grid
                    {
                        ColumnDefinitions = new ColumnDefinitionCollection { new ColumnDefinition(), new ColumnDefinition() },
                        ColumnSpacing = 10
                    };
                    grid1.Add(new Label { Text = $"Serii: {exercise.Series}", FontSize = 12 }, 0, 0);
                    grid1.Add(new Label { Text = $"Repetări: {exercise.Reps}", FontSize = 12 }, 1, 0);
                    exerciseLayout.Add(grid1);

                    var grid2 = new Grid
                    {
                        ColumnDefinitions = new ColumnDefinitionCollection { new ColumnDefinition(), new ColumnDefinition() },
                        ColumnSpacing = 10
                    };
                    grid2.Add(new Label { Text = $"Pauză: {exercise.BreakSeconds}s", FontSize = 12 }, 0, 0);
                    grid2.Add(new Label
                    {
                        Text = $"Calorii: {exercise.CaloriesBurned} kcal",
                        FontSize = 12,
                        TextColor = Colors.Orange,
                        FontAttributes = FontAttributes.Bold
                    }, 1, 0);
                    exerciseLayout.Add(grid2);

                    var seriesSlider = new Slider
                    {
                        Minimum = 0,
                        Maximum = exercise.Series,
                        Value = 0,
                        VerticalOptions = LayoutOptions.Center
                    };

                    var seriesCompletedLabel = new Label
                    {
                        Text = "Serii completate: 0",
                        FontSize = 12,
                        HorizontalTextAlignment = TextAlignment.Center
                    };

                    _exerciseControls[exercise.Id] = (seriesSlider, seriesCompletedLabel);

                    exerciseLayout.Add(seriesSlider);
                    exerciseLayout.Add(seriesCompletedLabel);

                    seriesSlider.ValueChanged += (sender, e) =>
                        OnSliderValueChanged(sender, e, exercise.Series, seriesCompletedLabel);

                    var completeButton = new Button
                    {
                        Text = "Marchează ca realizat",
                        BackgroundColor = Colors.LightCoral,
                        Padding = new Thickness(10)
                    };
                    completeButton.Clicked += async (sender, e) =>
                        await OnCompleteExerciseClicked(exercise, seriesSlider);
                    exerciseLayout.Add(completeButton);

                    exerciseFrame.Content = exerciseLayout;
                    ExercisesContainer.Add(exerciseFrame);
                }
            }
            catch (Exception ex)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                    await DisplayAlert("Eroare", $"Eroare la construirea listei: {ex.Message}", "OK"));
            }
        }

        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e, int maxSeries, Label label)
        {
            var slider = (Slider)sender;
            var completed = Math.Max(0, Math.Min((int)Math.Round(e.NewValue), maxSeries));
            slider.Value = completed;
            label.Text = $"Serii completate: {completed}/{maxSeries}";
        }

        private void OnSearchButtonPressed(object sender, EventArgs e)
        {
            var searchText = SearchBar?.Text;
            if (string.IsNullOrWhiteSpace(searchText))
                BuildExercisesList(_allExercises);
            else
                BuildExercisesList(_allExercises
                    .Where(ex => ex.Name.ToLower().Contains(searchText.ToLower()))
                    .ToList());
        }

        private async Task OnCompleteExerciseClicked(Exercise exercise, Slider slider)
        {
            try
            {
                var seriesCompleted = (int)slider.Value;

                if (seriesCompleted <= 0)
                {
                    await DisplayAlert("Eroare", "Te rugăm să selectezi cel puțin o serie completată", "OK");
                    return;
                }

                int userId = UserService.CurrentUser?.Id ?? 0;
                double caloriesBurned = exercise.CaloriesBurned * seriesCompleted;

                await _historyService.LogAsync(
                    userId,
                    exercise.Id,
                    exercise.Name,
                    seriesCompleted,
                    caloriesBurned);

                CalorieManager.AddBurnedCalories(caloriesBurned);

                await DisplayAlert("✓ Succes",
                    $"{exercise.Name} marcat ca realizat!\n-{caloriesBurned:F0} kcal arse", "OK");

                slider.Value = 0;
                await LoadTodayHistoryAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Eroare", $"Eroare la marcare exercițiu: {ex.Message}", "OK");
            }
        }

        private void UpdateCompletedExercisesDisplay()
        {
            try
            {
                BindableLayout.SetItemsSource(
                    CompletedExercisesContainer,
                    _todayHistory);

                var totalCaloriesBurned = _todayHistory.Sum(e => e.CaloriesBurned);
                TotalCaloriesBurnedLabel.Text = $"🔥 Total calorii arse azi: {totalCaloriesBurned:F0} kcal";
            }
            catch (Exception ex)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                    await DisplayAlert("Eroare", $"Eroare la actualizare afișaj: {ex.Message}", "OK"));
            }
        }
    }
}