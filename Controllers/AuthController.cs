using EnglishSandbox.Data;
using Microsoft.AspNetCore.Mvc;
using EnglishSandbox.Dtos;
using EnglishSandbox.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace EnglishSandbox.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly EnglishSandboxContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthController(
            EnglishSandboxContext context,
            IPasswordHasher<User> passwordHasher,
            IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterRequest request)
        {
            var login = request.Login.Trim().ToLowerInvariant();

            var user = new User(0, request.Name.Trim(), UserRole.Student);
            var passwordHash = _passwordHasher.HashPassword(user, request.Password);
            user.SetCredentials(login, passwordHash);

            _context.Users.Add(user);

            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateException exception)
                when (exception.InnerException is SqlException { Number: 2601 or 2627 })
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
            var user = _context.Users.SingleOrDefault(item => item.Login == login);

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
