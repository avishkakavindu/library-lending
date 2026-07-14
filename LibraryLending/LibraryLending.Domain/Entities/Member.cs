namespace LibraryLending.Domain.Entities
{
    public class Member
    {
        public Guid Id { get; }
        public string Name { get; private set; }
        public string Email { get; private set; }

        public Member(Guid id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
        }
    }
}
