using Fitness_App.Models;
using Fitness_App.Services;

namespace Fitness_App.Views
{
    public partial class MealsPage : ContentPage
    {
        private FoodService _foodService;

        private List<Food> _allFoods = new();
        private Dictionary<int, Entry> _quantityEntries = new();

        private static Meal _currentMeal = new() { Date = DateTime.Now };

        public MealsPage()
        {
            InitializeComponent();
            _foodService = new FoodService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _foodService.InitializeAsync();
            await LoadFoodsAsync();

            UpdateMealDisplay();
        }


        private async Task LoadFoodsAsync()
        {
            _allFoods = await _foodService.GetAllFoodsAsync();
            BuildFoodsList(_allFoods);
        }

        private void BuildFoodsList(List<Food> foods)
        {
            FoodsContainer.Children.Clear();
            _quantityEntries.Clear();

            foreach (var food in foods)
            {
                var frame = new Frame
                {
                    BorderColor = Colors.LightBlue,
                    CornerRadius = 10,
                    Padding = new Thickness(10),
                    HasShadow = true,
                    Margin = new Thickness(0, 5)
                };

                var layout = new VerticalStackLayout { Spacing = 8 };

                layout.Add(new Label
                {
                    Text = $"📌 {food.Name}",
                    FontSize = 16,
                    FontAttributes = FontAttributes.Bold
                });

                var grid1 = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitionCollection
                    { new ColumnDefinition(), new ColumnDefinition() },
                    ColumnSpacing = 10
                };
                grid1.Add(new Label { Text = $"Calorii: {food.Calories:F1} kcal/100g", FontSize = 12 }, 0, 0);
                grid1.Add(new Label { Text = $"Proteine: {food.Proteins:F1}g", FontSize = 12 }, 1, 0);
                layout.Add(grid1);

                var grid2 = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitionCollection
                    { new ColumnDefinition(), new ColumnDefinition() },
                    ColumnSpacing = 10
                };
                grid2.Add(new Label { Text = $"Grăsimi: {food.Fats:F1}g", FontSize = 12 }, 0, 0);
                grid2.Add(new Label { Text = $"Carbohidrați: {food.Carbohydrates:F1}g", FontSize = 12 }, 1, 0);
                layout.Add(grid2);

                var entry = new Entry
                {
                    Placeholder = "Cantitate (g)",
                    Keyboard = Keyboard.Numeric
                };
                _quantityEntries[food.Id] = entry;
                layout.Add(entry);

                var btn = new Button
                {
                    Text = "Adaugă la masă",
                    BackgroundColor = Colors.LightGreen,
                    Padding = new Thickness(10)
                };

                var capturedFood = food;
                var capturedEntry = entry;
                btn.Clicked += (s, e) => OnAddFoodToMealClicked(capturedFood, capturedEntry);
                layout.Add(btn);

                frame.Content = layout;
                FoodsContainer.Add(frame);
            }
        }

        private void OnSearchButtonPressed(object sender, EventArgs e)
        {
            var text = SearchBar.Text;
            BuildFoodsList(string.IsNullOrWhiteSpace(text)
                ? _allFoods
                : _allFoods.Where(f => f.Name.ToLower().Contains(text.ToLower())).ToList());
        }


        private void OnAddFoodToMealClicked(Food food, Entry quantityEntry)
        {
            if (string.IsNullOrWhiteSpace(quantityEntry.Text)
                || !double.TryParse(quantityEntry.Text, out double quantity)
                || quantity <= 0)
            {
                DisplayAlert("Eroare", $"Introdu o cantitate validă pentru {food.Name}", "OK");
                return;
            }

            var existing = _currentMeal.Foods.FirstOrDefault(f => f.Food.Id == food.Id);
            if (existing != null)
            {
                _currentMeal.Foods.Remove(existing);
                _currentMeal.Foods.Add(new MealItem(food, existing.Quantity + quantity));
            }
            else
            {
                _currentMeal.Foods.Add(new MealItem(food, quantity));
            }

            CalorieManager.AddConsumedCalories(food.GetCalories(quantity));

            quantityEntry.Text = string.Empty;

            UpdateMealDisplay();

            DisplayAlert("✓ Adăugat", $"{food.Name} — {quantity:F0}g\n+{food.GetCalories(quantity):F1} kcal", "OK");
        }


        private void UpdateMealDisplay()
        {
            MealItemsContainer.Children.Clear();

            EmptyMealLabel.IsVisible = _currentMeal.Foods.Count == 0;

            foreach (var item in _currentMeal.Foods)
            {
                var frame = new Frame
                {
                    BorderColor = Colors.MediumSeaGreen,
                    CornerRadius = 8,
                    Padding = new Thickness(10),
                    HasShadow = true,
                    BackgroundColor = Color.FromArgb("#F0FFF4"),
                    Margin = new Thickness(0, 3)
                };

                var layout = new VerticalStackLayout { Spacing = 4 };

                layout.Add(new Label
                {
                    Text = $"🍽 {item.Food.Name}  —  {item.Quantity:F0} g",
                    FontSize = 14,
                    FontAttributes = FontAttributes.Bold
                });

                layout.Add(new Label
                {
                    Text = $"🔥 {item.GetTotalCalories():F1} kcal",
                    FontSize = 12,
                    TextColor = Colors.OrangeRed
                });

                var macroGrid = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitionCollection
                    {
                        new ColumnDefinition(),
                        new ColumnDefinition(),
                        new ColumnDefinition()
                    },
                    ColumnSpacing = 6
                };
                macroGrid.Add(new Label { Text = $"P: {item.GetTotalProteins():F1}g", FontSize = 11, TextColor = Colors.SteelBlue }, 0, 0);
                macroGrid.Add(new Label { Text = $"G: {item.GetTotalFats():F1}g", FontSize = 11, TextColor = Colors.Goldenrod }, 1, 0);
                macroGrid.Add(new Label { Text = $"C: {item.GetTotalCarbohydrates():F1}g", FontSize = 11, TextColor = Colors.SeaGreen }, 2, 0);
                layout.Add(macroGrid);

                frame.Content = layout;
                MealItemsContainer.Add(frame);
            }

            TotalCaloriesLabel.Text =
                $"📊 Total: {_currentMeal.GetTotalCalories():F1} kcal  |  " +
                $"P: {_currentMeal.GetTotalProteins():F1}g  |  " +
                $"G: {_currentMeal.GetTotalFats():F1}g  |  " +
                $"C: {_currentMeal.GetTotalCarbohydrates():F1}g";
        }

    }
}
