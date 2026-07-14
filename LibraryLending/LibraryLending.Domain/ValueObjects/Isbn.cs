namespace LibraryLending.Domain.ValueObjects
{
    public sealed record Isbn
    {
        public string Value { get; }
        private Isbn(string value)
        {
            Value = value;
        }

        public static Isbn Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("ISBN cannot be null or empty.", nameof(value));
            }
            var digitOnly = value.Replace("-", string.Empty).Replace(" ", string.Empty);
            if (digitOnly.Length != 10 && digitOnly.Length != 13)
            {
                throw new ArgumentException("ISBN must be either 10 or 13 digits long.", nameof(value));
            }
            return new Isbn(digitOnly);
        }

        public override string ToString() => Value;
    }
}
