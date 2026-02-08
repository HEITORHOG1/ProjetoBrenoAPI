using ProjetoBrenoAPI.Models.Customers;

namespace ProjetoBrenoAPI.Application.Customers
{
    public interface ICustomerRegistrationService
    {
        Task<CustomerResponse> RegisterAsync(CustomerCreateRequest request, CancellationToken cancellationToken);
    }
}
