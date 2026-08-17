using System.Net.Http.Json;
using Blazored.LocalStorage;
using TaskFlow.Shared.Dtos;

namespace TaskFlow.Web.Services;

public class AuthService
{
    private readonly HttpClient _http;
    private readonly ILocalStorageService _localStorage;
    private readonly AuthStateProvider _authStateProvider;

    public AuthService(HttpClient http, ILocalStorageService localStorage, AuthStateProvider authStateProvider)
    {
        _http = http;
        _localStorage = localStorage;
        _authStateProvider = authStateProvider;
    }

    public async Task<string?> LoginAsync(LoginRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", request);
        if (!response.IsSuccessStatusCode)
        {
            return await response.Content.ReadAsStringAsync();
        }

        var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
        await CompleteLoginAsync(result!);
        return null;
    }

    public async Task<string?> RegisterAsync(RegisterRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", request);
        if (!response.IsSuccessStatusCode)
        {
            return await response.Content.ReadAsStringAsync();
        }

        var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
        await CompleteLoginAsync(result!);
        return null;
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync("authToken");
        _authStateProvider.NotifyUserLogout();
    }

    private async Task CompleteLoginAsync(AuthResponse result)
    {
        await _localStorage.SetItemAsync("authToken", result.Token);
        _authStateProvider.NotifyUserAuthentication();
    }
}
