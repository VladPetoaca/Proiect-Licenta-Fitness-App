using System.Security.Cryptography;
using Fitness_App.Models;
using SQLite;

namespace Fitness_App.Services
{

    public class AuthResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";

        public static AuthResult Ok(string msg = "") => new() { Success = true, Message = msg };
        public static AuthResult Fail(string msg) => new() { Success = false, Message = msg };
    }

    public class UserService
    {
        private readonly SQLiteAsyncConnection _db;
        private const string DatabasePath = "fitness_app.db";
        private static User _currentUser;

        private const int SaltSize = 16;        
        private const int HashSize = 32;        
        private const int Iterations = 100_000; 

        public UserService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, DatabasePath);
            _db = new SQLiteAsyncConnection(dbPath);
        }

        public async Task InitializeAsync()
        {
            await _db.CreateTableAsync<User>();
        }

        public static User CurrentUser
        {
            get => _currentUser;
            set => _currentUser = value;
        }

      
        public async Task<AuthResult> RegisterAsync(string email, string password, string fullName)
        {
            if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
                return AuthResult.Fail("Adresa de email nu este validă.");

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                return AuthResult.Fail("Parola trebuie să aibă cel puţin 6 caractere.");

            if (string.IsNullOrWhiteSpace(fullName))
                return AuthResult.Fail("Numele este obligatoriu.");

            email = email.Trim().ToLowerInvariant();

            try
            {
                var existingUser = await _db.Table<User>()
                    .Where(u => u.Email == email)
                    .FirstOrDefaultAsync();

                if (existingUser != null)
                    return AuthResult.Fail("Există deja un cont cu acest email.");

                var newUser = new User
                {
                    Email = email,
                    Password = HashPassword(password),
                    FullName = fullName.Trim(),
                    CreatedDate = DateTime.Now,
                    DailyCalorieGoal = 2000
                };

                await _db.InsertAsync(newUser);
                _currentUser = newUser;
                CalorieManager.DailyCalorieGoal = newUser.DailyCalorieGoal;

                return AuthResult.Ok("Cont creat cu succes.");
            }
            catch (SQLiteException)
            {
                return AuthResult.Fail("Există deja un cont cu acest email.");
            }
            catch (Exception ex)
            {
                return AuthResult.Fail($"Eroare la crearea contului: {ex.Message}");
            }
        }

     
        public async Task<AuthResult> LoginAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return AuthResult.Fail("Completează emailul şi parola.");

            email = email.Trim().ToLowerInvariant();

            try
            {
                var user = await _db.Table<User>()
                    .Where(u => u.Email == email)
                    .FirstOrDefaultAsync();

                
                if (user == null || !VerifyPassword(password, user.Password))
                    return AuthResult.Fail("Email sau parolă incorectă.");

                _currentUser = user;
                CalorieManager.DailyCalorieGoal = user.DailyCalorieGoal;

                return AuthResult.Ok("Autentificare reuşită.");
            }
            catch (Exception ex)
            {
                return AuthResult.Fail($"Eroare la autentificare: {ex.Message}");
            }
        }

        public static void Logout()
        {
            _currentUser = null;
            CalorieManager.Reset();
        }

        public async Task<bool> UpdateCalorieGoalAsync(int newGoal)
        {
            if (_currentUser == null || newGoal <= 0)
                return false;

            try
            {
                _currentUser.DailyCalorieGoal = newGoal;
                await _db.UpdateAsync(_currentUser);
                CalorieManager.DailyCalorieGoal = newGoal;
                return true;
            }
            catch
            {
                return false;
            }
        }

 
        private static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
        }

        private static bool VerifyPassword(string password, string stored)
        {
            try
            {
                var parts = stored.Split(':');
                if (parts.Length != 2)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] expectedHash = Convert.FromBase64String(parts[1]);

                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256,
                    expectedHash.Length);

                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
            }
            catch
            {
                return false;
            }
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}