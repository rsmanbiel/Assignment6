using System.Text.Json;
using ForumMini.Client.Models;

namespace ForumMini.Client.Services.Http;

public class HttpCommentService : ICommentService
{
    private readonly HttpClient _client;
    public HttpCommentService(HttpClient client) => _client = client;

    public async Task<CommentDto> AddCommentAsync(CreateCommentDto request)
    {
        var httpResponse = await _client.PostAsJsonAsync("comments", request);
        var content = await httpResponse.Content.ReadAsStringAsync();
        if (!httpResponse.IsSuccessStatusCode) throw new Exception(content);
        return JsonSerializer.Deserialize<CommentDto>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }

    public async Task<List<CommentDto>> GetForPostAsync(int postId)
    {
        var httpResponse = await _client.GetAsync($"posts/{postId}/comments");
        var content = await httpResponse.Content.ReadAsStringAsync();
        if (!httpResponse.IsSuccessStatusCode) throw new Exception(content);
        return JsonSerializer.Deserialize<List<CommentDto>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }
}
