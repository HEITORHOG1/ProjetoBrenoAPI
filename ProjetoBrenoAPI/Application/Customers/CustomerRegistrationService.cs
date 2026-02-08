using ProjetoBrenoAPI.Application.Addresses;
using ProjetoBrenoAPI.Domain.Customers;
using ProjetoBrenoAPI.Domain.ValueObjects;
using ProjetoBrenoAPI.Models.Customers;
using System.Text.RegularExpressions;

namespace ProjetoBrenoAPI.Application.Customers
{
    public sealed class CustomerRegistrationService : ICustomerRegistrationService
    {
        private static readonly Regex DigitsOnly = new Regex("\\D", RegexOptions.Compiled);
        private readonly IPostalCodeLookup _postalCodeLookup;
        private readonly ICustomerRepository _customerRepository;

        public CustomerRegistrationService(
            IPostalCodeLookup postalCodeLookup,
            ICustomerRepository customerRepository)
        {
            _postalCodeLookup = postalCodeLookup;
            _customerRepository = customerRepository;
        }

        public async Task<CustomerResponse> RegisterAsync(CustomerCreateRequest request, CancellationToken cancellationToken)
        {
            var cep = NormalizeDigits(request.Cep);
            var phone = NormalizeDigits(request.Phone);

            var addressData = await _postalCodeLookup.GetAddressAsync(cep, cancellationToken);
            if (addressData == null)
            {
                return CustomerResponse.InvalidCep(cep);
            }

            var address = Address.Create(
                addressData.Cep,
                addressData.Street,
                request.Number ?? string.Empty,
                request.Complement ?? string.Empty,
                addressData.District,
                addressData.City,
                addressData.State);

            var customer = Customer.Create(request.Name, request.Surname, phone, address);
            await _customerRepository.AddAsync(customer, cancellationToken);

            return CustomerResponse.From(customer);
        }

        private static string NormalizeDigits(string value)
        {
            return DigitsOnly.Replace(value, string.Empty);
        }
    }
}
