using System.Net.Http.Json;
using Blazored.LocalStorage;
using LtnSolution.FrontEnd.Providers;
using Microsoft.AspNetCore.Components.Authorization;

namespace LtnSolution.FrontEnd.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;
        private readonly AuthenticationStateProvider _authStateProvider;
        private readonly ILocalStorageService _localStorage;

        public AuthService(HttpClient http, AuthenticationStateProvider authStateProvider, ILocalStorageService localStorage)
        {
            _http = http;
            _authStateProvider = authStateProvider;
            _localStorage = localStorage;
        }

        public async Task Login(string username, string password)
        {
            var result = await _http.PostAsJsonAsync("api/account/login", new { Username = username, Password = password });
            var content = await result.Content.ReadFromJsonAsync<LoginResponse>();

            await _localStorage.SetItemAsync("authToken", content!.Token);
            ((CustomAuthStateProvider)_authStateProvider).NotifyUserAuthentication(username);
        }

        public async Task Logout()
        {
            // 1. Xóa token khỏi LocalStorage
            await _localStorage.RemoveItemAsync("authToken");

            // 2. Xóa Authorization Header khỏi HttpClient
            _http.DefaultRequestHeaders.Authorization = null;

            // 3. Thông báo cho Provider cập nhật lại trạng thái (về Unauthenticated)
            ((CustomAuthStateProvider)_authStateProvider).NotifyUserLogout();
        }
    }

    public class LoginResponse { public string? Token { get; set; } }
}
