using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjetoBrenoAPI.Domain.Customers;

namespace ProjetoBrenoAPI.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");
                entity.HasKey(customer => customer.Id);
                entity.Property(customer => customer.Name).HasMaxLength(120).IsRequired();
                entity.Property(customer => customer.Surname).HasMaxLength(120).IsRequired();
                entity.Property(customer => customer.Phone).HasMaxLength(20).IsRequired();

                entity.OwnsOne(customer => customer.Address, address =>
                {
                    address.Property(a => a.Cep).HasMaxLength(9).IsRequired();
                    address.Property(a => a.Street).HasMaxLength(160).IsRequired();
                    address.Property(a => a.Number).HasMaxLength(20);
                    address.Property(a => a.Complement).HasMaxLength(60);
                    address.Property(a => a.District).HasMaxLength(100).IsRequired();
                    address.Property(a => a.City).HasMaxLength(100).IsRequired();
                    address.Property(a => a.State).HasMaxLength(2).IsRequired();
                });
            });
        }
    }
}
