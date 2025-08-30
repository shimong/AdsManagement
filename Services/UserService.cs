using AdsManagement.Models;
using Microsoft.AspNetCore.Identity;
using System.Text.Json;

namespace AdsManagement.Services
{
    public class UserService
    {
        private readonly string _filePath = Path.Combine("Data", "users.json");
        private readonly object _lock = new();
        private List<User> _users = new();

        public UserService()
        {
            if (!Directory.Exists("Data"))
                Directory.CreateDirectory("Data");

            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                if (!string.IsNullOrWhiteSpace(json))
                    _users = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
            }
        }

        private void SaveChanges()
        {
            lock (_lock)
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                var json = JsonSerializer.Serialize(_users, options);
                File.WriteAllText(_filePath, json);
            }
        }

        public void AddUser(User user)
        {
            lock (_lock)
            {
                _users.Add(user);
                SaveChanges();
            }
        }

        public User? GetUserByUsername(string username)
        {
            return _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        public User? Authenticate(string username, string password)
        {
            var user = GetUserByUsername(username);
            if (user == null) return null;

            var passwordHasher = new PasswordHasher<User>();
            var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);

            return result == PasswordVerificationResult.Success ? user : null;
        }
    }
}
