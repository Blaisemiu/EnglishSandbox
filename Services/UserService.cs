using EnglishSandbox.Data;
using EnglishSandbox.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EnglishSandbox.Services
{
    public class UserService
    {
        private readonly EnglishSandboxContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        public UserService(EnglishSandboxContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }
        public User? GetById(int id)
        {
            var foundUser = _context.Users.FirstOrDefault(user => user.Id == id);
            return foundUser;
        }

        public void PromoteToTeacher(User user)
        {
            user.PromoteToTeacher();
            _context.SaveChanges();
        }

        public User? FindByLogin(string login)
        {
            var user = _context.Users.SingleOrDefault(item => item.Login == login);
            return user;
        }

        public bool TryAddUser(User user)
        {
            _context.Users.Add(user);

            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateException exception)
                when (exception.InnerException is SqlException { Number: 2601 or 2627 })
            {
                return false;
            }
            return true;
        }

        public void EnsureInitialAdmin(string? configuredLogin, string? password)
        {
            if (configuredLogin is null && password is null)
            {
                return;
            }

            if (_context.Users.Any(user => user.Role == UserRole.Admin))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(configuredLogin) ||
                string.IsNullOrWhiteSpace(password) ||
                password.Length < 8 ||
                password.Length > 128)
            {
                throw new InvalidOperationException(
                    "Укажи логин администратора и пароль длиной от 8 до 128 символов.");
            }

            var login = configuredLogin.Trim().ToLowerInvariant();

            if (login.Length > 450)
            {
                throw new InvalidOperationException(
                    "Логин администратора не должен быть длиннее 450 символов.");
            }

            if (_context.Users.Any(user => user.Login == login))
            {
                throw new InvalidOperationException(
                    "Логин администратора уже занят. Выбери другой в User Secrets.");
            }

            var admin = new User(0, "Administrator", UserRole.Admin);
            var passwordHash = _passwordHasher.HashPassword(admin, password);

            admin.SetCredentials(login, passwordHash);
            _context.Users.Add(admin);
            _context.SaveChanges();

        }
    }
}
