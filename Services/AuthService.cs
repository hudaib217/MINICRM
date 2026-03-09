using MiniCRM.DTOs;
using MiniCRM.Interfaces;
using MiniCRM.Models;
using MiniCRM.Helpers;

namespace MiniCRM.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly JwtHelper _jwtHelper;

        public AuthService(AppDbContext context, JwtHelper jwtHelper)
        {
            _context = context;
            _jwtHelper = jwtHelper;
        }

        public async Task<string> Register(RegisterDto dto)
        {
            var passwordHash = PasswordHasher.Hash(dto.Password);

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = passwordHash,
                Role = "Sales",
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return _jwtHelper.GenerateToken(user);
        }

        public async Task<string> Login(LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(x => x.Email == dto.Email);

            if (user == null)
                throw new Exception("User not found");

            bool verified = PasswordHasher.Verify(dto.Password, user.PasswordHash);

            if (!verified)
                throw new Exception("Invalid password");

            return _jwtHelper.GenerateToken(user);
        }
    }
}