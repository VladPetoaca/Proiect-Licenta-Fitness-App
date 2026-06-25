using Fitness_App.Services;

namespace Fitness_App.Views
{
    public partial class LoginPage : ContentPage
    {
        private UserService _userService;

        public LoginPage()
        {
            InitializeComponent();
            _userService = new UserService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _userService.InitializeAsync();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(EmailEntry.Text))
                {
                    await ShowNotification("⚠️ Email", "Introdu email-ul tău");
                    return;
                }

                if (string.IsNullOrWhiteSpace(PasswordEntry.Text))
                {
                    await ShowNotification("⚠️ Parolă", "Introdu parola");
                    return;
                }

                var result = await _userService.LoginAsync(EmailEntry.Text, PasswordEntry.Text);

                if (result.Success)
                {
                    var user = UserService.CurrentUser;

                    CalorieManager.DailyCalorieGoal = user.DailyCalorieGoal;
                    await CalorieManager.InitializeForUserAsync(user.Id);

                    await ShowNotification("✓ Succes", $"Bine ai venit, {user.FullName}!");
                    EmailEntry.Text = string.Empty;
                    PasswordEntry.Text = string.Empty;

                    await Shell.Current.GoToAsync("//main/home");
                }
                else
                {
                    await ShowNotification("❌ Eroare", result.Message);
                }
            }
            catch (Exception ex)
            {
                await ShowNotification("❌ Eroare", $"Eroare la login: {ex.Message}");
            }
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//register");
        }

        private async Task ShowNotification(string title, string message)
        {
            await DisplayAlert(title, message, "OK");
        }
    }
}