using System.Text.Json;
using ForumMini.Client.Models;

namespace ForumMini.Client.Services.Http;

public class HttpUserService : IUserService
{
    private readonly HttpClient _client;
    public HttpUserService(HttpClient client) => _client = client;

    public async Task<UserDto> AddUserAsync(CreateUserDto request)
    {
        var httpResponse = await _client.PostAsJsonAsync("users", request);
        var content = await httpResponse.Content.ReadAsStringAsync();
        if (!httpResponse.IsSuccessStatusCode) throw new Exception(content);
        return JsonSerializer.Deserialize<UserDto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var httpResponse = await _client.GetAsync("users");
        var content = await httpResponse.Content.ReadAsStringAsync();
        if (!httpResponse.IsSuccessStatusCode) throw new Exception(content);
        return JsonSerializer.Deserialize<List<UserDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }

    public async Task<UserDto> GetSingleAsync(int id)
    {
        var httpResponse = await _client.GetAsync($"users/{id}");
        var content = await httpResponse.Content.ReadAsStringAsync();
        if (!httpResponse.IsSuccessStatusCode) throw new Exception(content);
        return JsonSerializer.Deserialize<UserDto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }
}
