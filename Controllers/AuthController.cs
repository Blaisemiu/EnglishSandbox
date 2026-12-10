using EnglishSandbox.Dtos;
using EnglishSandbox.Models;
using EnglishSandbox.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EnglishSandbox.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthController(
            IPasswordHasher<User> passwordHasher,
            IConfiguration configuration,
            UserService userService)
        {
            _passwordHasher = passwordHasher;
            _configuration = configuration;
            _userService = userService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            var login = request.Login.Trim().ToLowerInvariant();

            var user = new User(0, request.Name.Trim(), UserRole.Student);
            var passwordHash = _passwordHasher.HashPassword(user, request.Password);
            user.SetCredentials(login, passwordHash);
            if (!_userService.TryAddUser(user))
            {
                return Conflict("Этот логин уже занят.");
            }



                return CreatedAtAction(
                nameof(UsersController.GetById),
                "Users",
                new { id = user.Id },
                new { user.Id, user.Name, user.Role });
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var login = request.Login.Trim().ToLowerInvariant();
            var user = _userService.FindByLogin(login);

            if (user == null || string.IsNullOrEmpty(user.PasswordHash))
            {
                return Unauthorized();
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, request.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized();
            }
            var key = new SymmetricSecurityKey(
    Convert.FromBase64String(_configuration["Jwt:SigningKey"]!));

            var claims = new[]
            {
    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
    new Claim("role", user.Role.ToString())
};

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return Ok(new
            {
                accessToken = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }

    }
}
