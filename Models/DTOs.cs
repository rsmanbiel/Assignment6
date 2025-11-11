namespace ForumMini.Client.Models;

// UserDto class for authentication (matching API contract)
// Note: Ensure your API returns "UserName" (capital N) to match this property
// If your API returns "Username" (lowercase n), you may need to update the API or add JsonPropertyName attribute
public class UserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = "";
}

// Keep record version for backward compatibility with existing services
public record UserDtoRecord(int Id, string Username);

public record PostDto(int Id, string Title, string Body, int UserId, string? Username);
public record CommentDto(int Id, string Body, int UserId, int PostId, string? Username);

public record CreateUserDto(string Username, string Password);
public record CreatePostDto(string Title, string Body, int UserId);
public record CreateCommentDto(string Body, int UserId, int PostId);

// Login request for authentication
public record LoginRequest(string UserName, string Password);
