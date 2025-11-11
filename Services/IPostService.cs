using ForumMini.Client.Models;

namespace ForumMini.Client.Services;

public interface IPostService
{
    Task<PostDto> AddPostAsync(CreatePostDto request);
    Task<List<PostDto>> GetAllAsync();
    Task<PostDto> GetSingleAsync(int id);
}
