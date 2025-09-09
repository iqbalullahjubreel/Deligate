using ConsoleHustle.Auth;
using ConsoleHustle.Models;

public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordService _passwordService;
        private readonly IJwtService _jwtService;
        private readonly ICookieService _cookieService;

        private const string AUTH_COOKIE_NAME = "auth_token";

        public AuthService(
            IUserRepository userRepository,
            IPasswordService passwordService,
            IJwtService jwtService,
            ICookieService cookieService)
        {
            _userRepository = userRepository;
            _passwordService = passwordService;
            _jwtService = jwtService;
            _cookieService = cookieService;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                var user = await _userRepository.GetByEmailAsync(request.Email);
                
                if (user == null || !user.IsActive)
                {
                    return new AuthResponse { Success = false, Message = "Invalid credentials" };
                }

                if (!_passwordService.VerifyPassword(request.Password, user.PasswordHash, user.Salt))
                {
                    return new AuthResponse { Success = false, Message = "Invalid credentials" };
                }

                // Generate JWT token
                var token = _jwtService.GenerateToken(user);

                // Store token in cookie
                _cookieService.SetCookie(AUTH_COOKIE_NAME, token, TimeSpan.FromHours(24));

                // Update last login
                user.LastLoginAt = DateTime.UtcNow;
                await _userRepository.UpdateAsync(user);

                return new AuthResponse 
                { 
                    Success = true, 
                    Message = "Login successful", 
                    Token = token, 
                    User = user 
                };
            }
            catch (Exception ex)
            {
                return new AuthResponse { Success = false, Message = $"Login failed: {ex.Message}" };
            }
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            try
            {
                if (await _userRepository.EmailExistsAsync(request.Email))
                {
                    return new AuthResponse { Success = false, Message = "Email already exists" };
                }

                var passwordHash = _passwordService.HashPassword(request.Password, out var salt);

                var user = new User
                {
                    Name = request.Name,
                    Email = request.Email,
                    Role = request.Role,
                    Company = request.Company,
                    PasswordHash = passwordHash,
                    Salt = salt
                };

                await _userRepository.CreateAsync(user);

                return new AuthResponse 
                { 
                    Success = true, 
                    Message = "Registration successful", 
                    User = user 
                };
            }
            catch (Exception ex)
            {
                return new AuthResponse { Success = false, Message = $"Registration failed: {ex.Message}" };
            }
        }

        public async Task LogoutAsync()
        {
            _cookieService.RemoveCookie(AUTH_COOKIE_NAME);
            await Task.CompletedTask;
        }

        public async Task<User?> GetCurrentUserAsync()
        {
            var token = _cookieService.GetCookie(AUTH_COOKIE_NAME);
            if (string.IsNullOrEmpty(token))
                return null;

            if (_jwtService.ValidateToken(token, out var userId))
            {
                return await _userRepository.GetByIdAsync(userId);
            }

            return null;
        }

        public bool IsAuthenticated()
        {
            var token = _cookieService.GetCookie(AUTH_COOKIE_NAME);
            if (string.IsNullOrEmpty(token))
                return false;

            return _jwtService.ValidateToken(token, out _);
        }
    }
