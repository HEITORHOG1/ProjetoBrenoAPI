namespace ProjetoBrenoAPI.Application.Addresses
{
    public interface IPostalCodeLookup
    {
        Task<PostalAddress?> GetAddressAsync(string cep, CancellationToken cancellationToken);
    }
}
