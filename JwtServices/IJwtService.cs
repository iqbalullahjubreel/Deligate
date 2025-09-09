using ConsoleHustle.Models;

    public interface IJwtService
    {
        string GenerateToken(User user);
        bool ValidateToken(string token, out int userId);
    }