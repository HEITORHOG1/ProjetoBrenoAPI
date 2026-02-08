namespace ProjetoBrenoAPI.Application.Addresses
{
    public sealed class PostalAddress
    {
        public string Cep { get; init; } = string.Empty;
        public string Street { get; init; } = string.Empty;
        public string District { get; init; } = string.Empty;
        public string City { get; init; } = string.Empty;
        public string State { get; init; } = string.Empty;
        public string Complement { get; init; } = string.Empty;
    }
}
