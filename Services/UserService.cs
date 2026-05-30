using POS_Cafe.DTOs;
using POS_Cafe.Models;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace POS_Cafe.Services
{
    public class UserService
    {
        private readonly HttpClient _http;

        public UserService(HttpClient http)
        {
            _http = http;
        }
        public async Task<List<RoleDto>> GetRoles()
        {
            return await _http.GetFromJsonAsync<List<RoleDto>>("api/roles")
                   ?? new();
        }
        public async Task<List<UserDto>> GetUsers()
        {
            return await _http.GetFromJsonAsync<List<UserDto>>("api/users") ?? new();
        }

        public async Task CreateUser(CreateUserRequest request)
        {
            var response = await _http.PostAsJsonAsync("api/users", request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
        }

        public async Task UpdateUser(Guid id, CreateUserRequest request)
        {
            var response = await _http.PutAsJsonAsync($"api/users/{id}", request);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
        }

        public async Task DeleteUser(Guid id)
        {
            var response = await _http.DeleteAsync($"api/users/{id}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }
        }
    }
}
