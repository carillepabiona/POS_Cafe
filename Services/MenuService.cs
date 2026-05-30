using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using POS_Cafe.DTOs;

namespace POS_Cafe.Services
{
    public class MenuService
    {
        private readonly HttpClient _http;

        public MenuService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<MenuItemDto>> GetItems()
            => await _http.GetFromJsonAsync<List<MenuItemDto>>("api/menu/items");

        public async Task CreateItem(MenuItemDto dto)
            => await _http.PostAsJsonAsync("api/menu/items", dto);

        public async Task UpdateItem(Guid id, MenuItemDto dto)
            => await _http.PutAsJsonAsync($"api/menu/items/{id}", dto);

        public async Task DeleteItem(Guid id)
            => await _http.DeleteAsync($"api/menu/items/{id}");
    }
}
