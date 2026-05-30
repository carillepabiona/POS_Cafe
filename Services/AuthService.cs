// Services/AuthService.cs
using System.Net.Http.Json;
using POS_Cafe.Models;

namespace POS_Cafe.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<LoginResult?> LoginAsync(string username, string password)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", new
            {
                Username = username,
                Password = password
            });

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<LoginResult>();
        }

        public async Task<(bool Success, string Message)> RegisterAsync(
            string fullName, string username, string password, string roleName)  // ✅ added roleName
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", new
            {
                FullName = fullName,
                Username = username,
                Password = password,
                RoleName = roleName     // ✅ send to API
            });

            var body = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
                return (true, "Account created! You can now log in.");

            return (false, body.Trim('"'));
        }
    }
}