using System.ComponentModel.DataAnnotations;

namespace ProjetoBrenoAPI.Models.Auth
{
    public sealed class LoginRequest
    {
        [Required]
        [MaxLength(256)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(128)]
        public string Password { get; set; } = string.Empty;
    }
}
