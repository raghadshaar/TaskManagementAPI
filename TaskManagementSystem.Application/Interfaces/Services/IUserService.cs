using TaskManagementSystem.Application.DTOs.User;
using TaskManagementSystem.Application.DTOs.Users;

namespace TaskManagementSystem.Application.Interfaces.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetUsersAsync();
    Task<UserDto> CreateUserAsync(CreateUserDto userDto);
    Task<UserDto?> GetUserByIdAsync(int id, int userId);
    Task<UserDto?> UpdateUserAsync(int id, CreateUserDto userDto, int userId);
    Task<bool> DeleteUserAsync(int id, int userId);
    Task<string?> LoginAsync(LoginDto loginDto);
}