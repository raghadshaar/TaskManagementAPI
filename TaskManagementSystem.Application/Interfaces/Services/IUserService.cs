using TaskManagementSystem.Application.DTOs.User;
using TaskManagementSystem.Application.DTOs.Users;

namespace TaskManagementSystem.Application.Interfaces.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetUsersAsync();
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<UserDto> CreateUserAsync(CreateUserDto userDto);
    Task<UserDto?> UpdateUserAsync(int id, CreateUserDto userDto);
    Task<bool> DeleteUserAsync(int id);
    Task<string?> LoginAsync(LoginDto loginDto);
}