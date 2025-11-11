using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Json;
using ForumMini.Client.Models;

namespace ForumMini.Client.Auth;

public class SimpleAuthProvider : AuthenticationStateProvider
{
    private readonly HttpClient http;
    private ClaimsPrincipal? current;

    public SimpleAuthProvider(HttpClient http) => this.http = http;

    public async Task Login(string userName, string password)
    {
        var resp = await http.PostAsJsonAsync("auth/login", new LoginRequest(userName, password));
        var content = await resp.Content.ReadAsStringAsync();
        if (!resp.IsSuccessStatusCode) throw new Exception(content);

        var user = JsonSerializer.Deserialize<UserDto>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        })!;

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.UserName),
            new("Id", user.Id.ToString())
        };

        current = new ClaimsPrincipal(new ClaimsIdentity(claims, "apiauth"));
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(current)));
    }

    public void Logout()
    {
        current = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(current)));
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
        => Task.FromResult(new AuthenticationState(current ?? new ClaimsPrincipal(new ClaimsIdentity())));
}

