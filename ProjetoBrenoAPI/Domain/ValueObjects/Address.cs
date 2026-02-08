namespace ProjetoBrenoAPI.Domain.ValueObjects
{
    public sealed class Address
    {
        public string Cep { get; private set; } = string.Empty;
        public string Street { get; private set; } = string.Empty;
        public string Number { get; private set; } = string.Empty;
        public string Complement { get; private set; } = string.Empty;
        public string District { get; private set; } = string.Empty;
        public string City { get; private set; } = string.Empty;
        public string State { get; private set; } = string.Empty;

        private Address()
        {
        }

        private Address(
            string cep,
            string street,
            string number,
            string complement,
            string district,
            string city,
            string state)
        {
            Cep = cep;
            Street = street;
            Number = number;
            Complement = complement;
            District = district;
            City = city;
            State = state;
        }

        public static Address Create(
            string cep,
            string street,
            string number,
            string complement,
            string district,
            string city,
            string state)
        {
            if (string.IsNullOrWhiteSpace(cep))
            {
                throw new ArgumentException("Cep is required.", nameof(cep));
            }

            if (string.IsNullOrWhiteSpace(street))
            {
                throw new ArgumentException("Street is required.", nameof(street));
            }

            if (string.IsNullOrWhiteSpace(district))
            {
                throw new ArgumentException("District is required.", nameof(district));
            }

            if (string.IsNullOrWhiteSpace(city))
            {
                throw new ArgumentException("City is required.", nameof(city));
            }

            if (string.IsNullOrWhiteSpace(state))
            {
                throw new ArgumentException("State is required.", nameof(state));
            }

            return new Address(
                cep.Trim(),
                street.Trim(),
                number.Trim(),
                complement?.Trim() ?? string.Empty,
                district.Trim(),
                city.Trim(),
                state.Trim());
        }
    }
}
