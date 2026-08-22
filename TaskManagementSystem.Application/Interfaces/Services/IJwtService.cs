namespace TaskManagementSystem.Application.Interfaces.Services;

public interface IJwtService
{
    string GenerateToken(int userId, string email);
}