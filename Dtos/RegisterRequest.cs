using System.ComponentModel.DataAnnotations;

namespace EnglishSandbox.Dtos
{
    public class RegisterRequest
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(450)]
        public string Login { get; set; } = string.Empty;

        [Required, StringLength(128, MinimumLength = 15)]
        public string Password { get; set; } = string.Empty;
    }
}
