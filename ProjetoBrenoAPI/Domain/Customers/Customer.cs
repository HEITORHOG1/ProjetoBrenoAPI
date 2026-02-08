using ProjetoBrenoAPI.Domain.ValueObjects;

namespace ProjetoBrenoAPI.Domain.Customers
{
    public sealed class Customer
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Surname { get; private set; } = string.Empty;
        public string Phone { get; private set; } = string.Empty;
        public Address Address { get; private set; } = default!;

        private Customer()
        {
        }

        private Customer(string name, string surname, string phone, Address address)
        {
            Id = Guid.NewGuid();
            Name = name;
            Surname = surname;
            Phone = phone;
            Address = address;
        }

        public static Customer Create(string name, string surname, string phone, Address address)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name is required.", nameof(name));
            }

            if (string.IsNullOrWhiteSpace(surname))
            {
                throw new ArgumentException("Surname is required.", nameof(surname));
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                throw new ArgumentException("Phone is required.", nameof(phone));
            }

            return new Customer(name.Trim(), surname.Trim(), phone.Trim(), address);
        }
    }
}
