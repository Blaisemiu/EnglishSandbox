using System.Text.Json.Serialization;
namespace EnglishSandbox.Models
{
    public class User
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public UserRole Role { get; private set; }
        public string? Login { get; private set; }

        [JsonIgnore]
        public string? PasswordHash { get; private set; }
        public User(int id, string name, UserRole role)
        {
            Id = id;
            Name = name;
            Role = role;
        }

        public void Rename(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
            {
                throw new ArgumentException("Имя пользователя не может быть пустым");
            }
            Name = newName.Trim();
        }

        internal void PromoteToTeacher()
        {
            if (Role != UserRole.Student)
            {
                throw new InvalidOperationException(
                    "Назначить преподавателем можно только ученика.");
            }

            Role = UserRole.Teacher;
        }

        internal void SetCredentials(string login, string passwordHash)
        {
            Login = login;
            PasswordHash = passwordHash;
        }
    }
    public enum UserRole
    {
        Student = 0,
        Teacher = 1,
        Admin = 2
    }
}
