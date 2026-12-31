namespace Inventory.Domain.Entities
{
    public class Person : BaseEntity<Guid>
    {
        public string FirstName { get; private set; } = null!;
        public string LastName { get; private set; } = null!;
        public DateTime DateOfBirth { get; private set; }
        public EnGander Gander { get; private set; }

        public User User { get; private set; } = null!;

        private Person(Guid id, string firstName, string lastName, DateTime dateOfBirth, EnGander gander)
        : base(id)
        {
            
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Gander = gander;
        }

        public static Person Create(string firstName, string lastName, DateTime dateOfBirth, EnGander gander)
        {
            validateData(firstName, lastName, dateOfBirth);
            return new Person(Guid.NewGuid(), firstName, lastName, dateOfBirth, gander);
        }
        public void Update(string firstName, string lastName, DateTime dateOfBirth)
        {
            validateData(firstName, lastName, dateOfBirth);

            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            ModifiedDate = DateTime.UtcNow;
        }

        private static void validateData(string firstName, string lastName, DateTime dateOfBirth)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new DomainException("FirstName cannot be empty");
            if (string.IsNullOrWhiteSpace(lastName))
                throw new DomainException("LastName cannot be empty");
            if (dateOfBirth == default)
                throw new DomainException("DateOfBirth must be provided");
        }

    }
}
