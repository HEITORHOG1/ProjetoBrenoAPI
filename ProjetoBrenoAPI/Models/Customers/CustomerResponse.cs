using ProjetoBrenoAPI.Domain.Customers;

namespace ProjetoBrenoAPI.Models.Customers
{
    public sealed class CustomerResponse
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string Surname { get; init; } = string.Empty;
        public string Phone { get; init; } = string.Empty;
        public string Cep { get; init; } = string.Empty;
        public string Street { get; init; } = string.Empty;
        public string Number { get; init; } = string.Empty;
        public string Complement { get; init; } = string.Empty;
        public string District { get; init; } = string.Empty;
        public string City { get; init; } = string.Empty;
        public string State { get; init; } = string.Empty;
        public bool CepFound { get; init; }

        public static CustomerResponse InvalidCep(string cep)
        {
            return new CustomerResponse
            {
                Cep = cep,
                CepFound = false
            };
        }

        public static CustomerResponse From(Customer customer)
        {
            return new CustomerResponse
            {
                Id = customer.Id,
                Name = customer.Name,
                Surname = customer.Surname,
                Phone = customer.Phone,
                Cep = customer.Address.Cep,
                Street = customer.Address.Street,
                Number = customer.Address.Number,
                Complement = customer.Address.Complement,
                District = customer.Address.District,
                City = customer.Address.City,
                State = customer.Address.State,
                CepFound = true
            };
        }
    }
}
