using ForumMini.Client.Models;

namespace ForumMini.Client.Services;

public interface ICommentService
{
    Task<CommentDto> AddCommentAsync(CreateCommentDto request);
    Task<List<CommentDto>> GetForPostAsync(int postId);
}
