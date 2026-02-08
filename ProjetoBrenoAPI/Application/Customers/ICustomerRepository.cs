using ProjetoBrenoAPI.Domain.Customers;

namespace ProjetoBrenoAPI.Application.Customers
{
    public interface ICustomerRepository
    {
        Task AddAsync(Customer customer, CancellationToken cancellationToken);
    }
}
