using Bank_API.Config;
using Bank_API.DTOs.Response;
using Bank_API.DTOs.User;
using Bank_API.Exceptions;
using Bank_API.Models;
using Bank_API.Repositories.Interfaces;
using Bank_API.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Bank_API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly JwtSettings _jwtSettings;

        public AuthService(IUserRepository userRepository, IRoleRepository roleRepository, IOptions<JwtSettings> jwtSettings)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _jwtSettings = jwtSettings.Value;
        }

        // Register Admin only
        public async Task<UserResponseDTO> RegisterAdminAsync(RegisterUserDTO dto)
        {
            // Check duplicate username
            if (await _userRepository.UserExistsAsync(dto.Username))
                throw new ConflictException($"Username '{dto.Username}' is already taken");

            // Fetch Admin role
            var role = await _roleRepository.GetRoleByNameAsync("Admin")
                ?? throw new NotFoundException("Admin role not found");

            // Hash password
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            // Create user
            var user = new User
            {
                Username = dto.Username,
                Password = hashedPassword,
                RoleId = role.RoleId
            };

            var createdUser = await _userRepository.AddUserAsync(user);

            return new UserResponseDTO
            {
                UserId = createdUser.UserId,
                Username = createdUser.Username,
                RoleName = role.Name
            };
        }

        // Login — validate credentials and return JWT token
        public async Task<string> LoginAsync(LoginDTO dto)
        {
            // Check if user exists
            var user = await _userRepository.GetUserByUsernameAsync(dto.Username)
                ?? throw new UnauthorizedException("Invalid username or password");

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
                throw new UnauthorizedException("Invalid username or password");

            // Generate and return JWT token
            return GenerateJwtToken(user);
        }

        // Generate JWT token with user claims
        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Claims — data embedded inside the token
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),   // UserId
                new Claim(ClaimTypes.Name,           user.Username),            // Username
                new Claim(ClaimTypes.Role,           user.Role.Name)            // Role name
            };

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(_jwtSettings.ExpiryHours),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
