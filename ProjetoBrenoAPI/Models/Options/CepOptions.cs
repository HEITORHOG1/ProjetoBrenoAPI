using System.ComponentModel.DataAnnotations;

namespace ProjetoBrenoAPI.Models.Options
{
    public sealed class CepOptions
    {
        public const string SectionName = "Cep";

        [Required]
        public string BaseUrl { get; set; } = "https://viacep.com.br/ws/";
    }
}
