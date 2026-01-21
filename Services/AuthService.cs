using ExpenseTracker.DTOs;
using ExpenseTracker.Repositories;

namespace ExpenseTracker.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtService _jwtService;

        public AuthService(IUserRepository userRepository, JwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }
        public void Register(RegisterDto dto)
        {
            var existingUser = _userRepository.GetByEmail(dto.Email);
            if (existingUser != null)
            {
                throw new Exception("User already exists");
            }

            var user = new Models.User
            {
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _userRepository.Create(user);
        }
         public string Login(LoginDto dto)
        {
            var user = _userRepository.GetByEmail(dto.Email);

            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("Invalid credentials");

            return _jwtService.GenerateToken(user);
        }
    }
}