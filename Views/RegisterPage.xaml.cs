using Fitness_App.Services;

namespace Fitness_App.Views
{
    public partial class RegisterPage : ContentPage
    {
        private UserService _userService;

        public RegisterPage()
        {
            InitializeComponent();
            _userService = new UserService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _userService.InitializeAsync();
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NameEntry.Text))
                { await ShowNotification("Nume", "Introdu-ți numele complet"); return; }

                if (string.IsNullOrWhiteSpace(EmailEntry.Text))
                { await ShowNotification("Email", "Introdu email-ul"); return; }

                if (string.IsNullOrWhiteSpace(PasswordEntry.Text))
                { await ShowNotification("Parolă", "Introdu parola"); return; }

                if (string.IsNullOrWhiteSpace(ConfirmPasswordEntry.Text))
                { await ShowNotification("Confirmare", "Confirmă parola"); return; }

                if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
                { await ShowNotification("Eroare", "Parolele nu se potrivesc"); return; }

                var result = await _userService.RegisterAsync(
                    EmailEntry.Text, PasswordEntry.Text, NameEntry.Text);

                if (result.Success)
                {
                    var user = UserService.CurrentUser;

                    CalorieManager.DailyCalorieGoal = user.DailyCalorieGoal;
                    await CalorieManager.InitializeForUserAsync(user.Id);

                    await ShowNotification("Succes", "Cont creat! Te-ai autentificat automat.");

                    NameEntry.Text = string.Empty;
                    EmailEntry.Text = string.Empty;
                    PasswordEntry.Text = string.Empty;
                    ConfirmPasswordEntry.Text = string.Empty;

                    await Shell.Current.GoToAsync("//main/home");
                }
                else
                {
                    await ShowNotification("Eroare", result.Message);
                }
            }
            catch (Exception ex)
            {
                await ShowNotification("Eroare", $"Eroare la înregistrare: {ex.Message}");
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//login");
        }

        private async Task ShowNotification(string title, string message)
        {
            await DisplayAlert(title, message, "OK");
        }
    }
}