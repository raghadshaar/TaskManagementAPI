using AutoMapper;
using TaskManagementSystem.Application.DTOs.User;
using TaskManagementSystem.Application.DTOs.Users;
using TaskManagementSystem.Application.Interfaces.Repositories;
using TaskManagementSystem.Application.Interfaces.Services;
using TaskManagementSystem.Domain.Entities;

namespace TaskManagementSystem.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IMapper _mapper;
    private readonly IJwtService _jwtService;

    public UserService(IUserRepository userRepository, IPasswordHasher passwordHasher, IMapper mapper, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
        _jwtService = jwtService;
    }

    public async Task<IEnumerable<UserDto>> GetUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<UserDto>>(users);
    }

    public async Task<UserDto?> GetUserByIdAsync(int id, int userId)
    {
        if (id != userId)
        {
            throw new UnauthorizedAccessException(
                "You are not allowed to access this user.");
        }

        var user = await _userRepository.GetByIdAsync(id);

        return user == null
            ? null
            : _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto> CreateUserAsync(CreateUserDto userDto)
    {
        var existingUser = await _userRepository.GetByEmailAsync(userDto.Email);

        if (existingUser != null)
        {
            throw new InvalidOperationException(
                "A user with the same email already exists.");
        }

        var user = new User
        {
            Name = userDto.Name,
            Email = userDto.Email,
            PasswordHash = _passwordHasher.HashPassword(userDto.Password)
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveAsync();

        return _mapper.Map<UserDto>(user);
    }

    public async Task<UserDto?> UpdateUserAsync(int id, CreateUserDto userDto, int userId)
    {
        if (id != userId)
        {
            throw new UnauthorizedAccessException(
                "You are not allowed to update this user.");
        }

        var user = await _userRepository.GetByIdAsync(id);

        if (user == null)
        {
            return null;
        }

        var existingUser = await _userRepository.GetByEmailAsync(userDto.Email);

        if (existingUser != null && existingUser.Id != id)
        {
            throw new InvalidOperationException(
                "A user with the same email already exists.");
        }

        user.Name = userDto.Name;
        user.Email = userDto.Email;
        user.PasswordHash = _passwordHasher.HashPassword(userDto.Password);

        _userRepository.Update(user);
        await _userRepository.SaveAsync();

        return _mapper.Map<UserDto>(user);
    }

    public async Task<bool> DeleteUserAsync(int id, int userId)
    {
        if (id != userId)
        {
            throw new UnauthorizedAccessException(
                "You are not allowed to delete this user.");
        }

        var user = await _userRepository.GetByIdAsync(id);

        if (user == null)
        {
            return false;
        }

        _userRepository.Delete(user);
        await _userRepository.SaveAsync();

        return true;
    }

    public async Task<string?> LoginAsync(LoginDto loginDto)
    {
        var user = await _userRepository.GetByEmailAsync(loginDto.Email);

        if (user == null)
        {
            return null;
        }

        var isPasswordValid = _passwordHasher.VerifyPassword(
            loginDto.Password,
            user.PasswordHash);

        if (!isPasswordValid)
        {
            return null;
        }

        return _jwtService.GenerateToken(user.Id, user.Email);
    }
}