
public class PasswordService : IPasswordService
{
    public string HashPassword(string password, out string salt)
    {
        salt = BCrypt.Net.BCrypt.GenerateSalt();
        return BCrypt.Net.BCrypt.HashPassword(password, salt);
    }

    public bool VerifyPassword(string password, string hash, string salt)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}





 public static class AuthSetup
    {
        public static IAuthService CreateAuthService()
        {
            var userRepository = new UserRepository();
            var passwordService = new PasswordService();
            var jwtService = new JwtService("your-super-secret-key-that-should-be-at-least-256-bits-long!");
            var cookieService = new CookieService();

            return new AuthService(userRepository, passwordService, jwtService, cookieService);
        }
    }