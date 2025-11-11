using System.Text.Json;
using ForumMini.Client.Models;

namespace ForumMini.Client.Services.Http;

public class HttpPostService : IPostService
{
    private readonly HttpClient _client;
    public HttpPostService(HttpClient client) => _client = client;

    public async Task<PostDto> AddPostAsync(CreatePostDto request)
    {
        var httpResponse = await _client.PostAsJsonAsync("posts", request);
        var content = await httpResponse.Content.ReadAsStringAsync();
        if (!httpResponse.IsSuccessStatusCode) throw new Exception(content);
        return JsonSerializer.Deserialize<PostDto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }

    public async Task<List<PostDto>> GetAllAsync()
    {
        var httpResponse = await _client.GetAsync("posts");
        var content = await httpResponse.Content.ReadAsStringAsync();
        if (!httpResponse.IsSuccessStatusCode) throw new Exception(content);
        return JsonSerializer.Deserialize<List<PostDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }

    public async Task<PostDto> GetSingleAsync(int id)
    {
        var httpResponse = await _client.GetAsync($"posts/{id}");
        var content = await httpResponse.Content.ReadAsStringAsync();
        if (!httpResponse.IsSuccessStatusCode) throw new Exception(content);
        return JsonSerializer.Deserialize<PostDto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }
}
