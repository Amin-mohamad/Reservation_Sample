using ReservationSystem.Core.DTOs;
using ReservationSystem.Core.Entities;
using ReservationSystem.Core.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ReservationSystem.Core.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly string _jwtKey;

        public AuthService(IUnitOfWork unitOfWork, string jwtKey)
        {
            _unitOfWork = unitOfWork;
            _jwtKey = jwtKey;
        }

        public async Task Register(RegisterUserDto dto)
        {
            var userExists = (await _unitOfWork.Users.FindAsync(u => u.UserName == dto.UserName || u.Email == dto.Email)).Any();
            if (userExists)
                throw new Exception("User already exists with this username or email");

            var user = new User
            {
                Name = dto.Name,
                UserName = dto.UserName,
                Email = dto.Email,
                Password = PasswordHasher.Hash(dto.Password),
                RoleId = 1 // Default role, needs seeding: CanReserve=true
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveAsync();
        }

        public async Task<string> Login(LoginDto dto)
        {
            var user = (await _unitOfWork.Users.FindAsync(u => u.UserName == dto.UserName))
                .FirstOrDefault();

            if (user == null || user.Password != PasswordHasher.Hash(dto.Password))
                throw new Exception("Invalid username or password");

            return GenerateToken(user);
        }
        private string GenerateToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role?.Name ?? "User")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1), // or your preferred expiration
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
