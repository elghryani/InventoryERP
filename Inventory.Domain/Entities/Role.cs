namespace Inventory.Domain.Entities
{
    public class Role : BaseEntity<int>
    {
        public string Name { get; private set; } = null!;

        public List<User> Users { get; private set; } = new List<User>();

        private Role(int id, string name)
        : base(id)
        {
            Name = name;
        }

        public static Role Create(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Role name cannot be empty");
            return new Role(0, name);
        }
    }
}

