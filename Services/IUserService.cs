using ForumMini.Client.Models;

namespace ForumMini.Client.Services;

public interface IUserService
{
    Task<UserDto> AddUserAsync(CreateUserDto request);
    Task<List<UserDto>> GetAllAsync();
    Task<UserDto> GetSingleAsync(int id);
}
