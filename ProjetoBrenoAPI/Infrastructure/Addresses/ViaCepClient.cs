using ProjetoBrenoAPI.Application.Addresses;
using System.Net.Http.Json;

namespace ProjetoBrenoAPI.Infrastructure.Addresses
{
    public sealed class ViaCepClient : IPostalCodeLookup
    {
        private readonly HttpClient _httpClient;

        public ViaCepClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PostalAddress?> GetAddressAsync(string cep, CancellationToken cancellationToken)
        {
            var response = await _httpClient.GetFromJsonAsync<ViaCepResponse>($"{cep}/json/", cancellationToken);
            if (response == null || response.Erro)
            {
                return null;
            }

            return new PostalAddress
            {
                Cep = response.Cep ?? string.Empty,
                Street = response.Logradouro ?? string.Empty,
                District = response.Bairro ?? string.Empty,
                City = response.Localidade ?? string.Empty,
                State = response.Uf ?? string.Empty,
                Complement = response.Complemento ?? string.Empty
            };
        }
    }
}
