namespace TaskManagementSystem.Application.Interfaces.Services;

public interface IPasswordHasher
{
    string HashPassword(string password);
}