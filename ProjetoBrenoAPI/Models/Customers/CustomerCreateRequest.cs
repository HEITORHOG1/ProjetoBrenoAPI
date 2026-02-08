using System.ComponentModel.DataAnnotations;

namespace ProjetoBrenoAPI.Models.Customers
{
    public sealed class CustomerCreateRequest
    {
        [Required]
        [MaxLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(120)]
        public string Surname { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [MaxLength(9)]
        [RegularExpression("^\\d{5}-?\\d{3}$", ErrorMessage = "Cep must be in format 00000-000.")]
        public string Cep { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Number { get; set; }

        [MaxLength(60)]
        public string? Complement { get; set; }
    }
}
