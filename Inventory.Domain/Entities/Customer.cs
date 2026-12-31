namespace Inventory.Domain.Entities
{
    public class Customer : BaseEntity<Guid>
    {
        public Guid UserId { get; private set; }
        public User User { get; private set; } = null!;

        private Customer(Guid id,Guid userId)
        : base(id)
        {
            UserId = userId;
        }

        public static Customer Create(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new DomainException("UserId cannot be empty");

            return new Customer(Guid.NewGuid(), userId);
        }
    }
}

