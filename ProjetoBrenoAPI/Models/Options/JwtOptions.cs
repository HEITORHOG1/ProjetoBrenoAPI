using System.ComponentModel.DataAnnotations;

namespace ProjetoBrenoAPI.Models.Options
{
    public sealed class JwtOptions
    {
        public const string SectionName = "Jwt";

        [Required]
        public string Key { get; set; } = string.Empty;

        [Required]
        public string Issuer { get; set; } = string.Empty;

        [Required]
        public string Audience { get; set; } = string.Empty;

        [Range(1, 1440)]
        public int ExpiresMinutes { get; set; } = 60;
    }
}
