using System.ComponentModel.DataAnnotations;

namespace EnglishSandbox.Dtos
{
    public class LoginRequest
    {
        [Required, StringLength(450)]
        public string Login { get; set; } = string.Empty;

        [Required, StringLength(128)]
        public string Password { get; set; } = string.Empty;
    }
}
