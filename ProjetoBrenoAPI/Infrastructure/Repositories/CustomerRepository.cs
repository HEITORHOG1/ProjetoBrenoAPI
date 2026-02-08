using Microsoft.EntityFrameworkCore;
using ProjetoBrenoAPI.Application.Customers;
using ProjetoBrenoAPI.Data;
using ProjetoBrenoAPI.Domain.Customers;

namespace ProjetoBrenoAPI.Infrastructure.Repositories
{
    public sealed class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _dbContext;

        public CustomerRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(Customer customer, CancellationToken cancellationToken)
        {
            await _dbContext.Set<Customer>().AddAsync(customer, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
