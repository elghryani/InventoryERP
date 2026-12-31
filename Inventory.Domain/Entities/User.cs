namespace Inventory.Domain.Entities
{


    public class User : BaseEntity<Guid>
    {
        public string UserName { get; private set; } = null!;
        public string? Email { get; private set; }
        public string PhoneNumber { get; private set; } = null!;
        public string PasswordHash { get; private set; } = null!;
        public Guid PersonId { get; private set; }
        public int RoleId { get; private set; }
        public Person Person { get; private set; } = null!;
        public Role Role { get; private set; } = null!;
        public Customer? Customer { get; private set; }
        public bool IsActive { get; private set; }


        private User(Guid id, string userName, string? email, string phoneNumber, string passwordHash, Guid personId, int roleId)
        : base(id)
        {
            UserName = userName;
            Email = email;
            PhoneNumber = phoneNumber;
            PasswordHash = passwordHash;
            PersonId = personId;
            RoleId = roleId;
            IsActive = true;
        }
        public static User Create(string userName, string? email, string phoneNumber, string passwordHash, Guid personId, int roleId)
        {

            validateData(userName, email, phoneNumber);
            return new User(Guid.NewGuid(), userName, email, phoneNumber, passwordHash, personId, roleId);
        }

        public void Update(string userName, string? email, string phoneNumber)
        {

            validateData(userName, email, phoneNumber);

            UserName = userName;
            Email = email;
            PhoneNumber = phoneNumber;
            SetModifiedDate();
        }

        public void ChangePassword(string passwordHash)
        {
            PasswordHash = passwordHash;
            SetModifiedDate();
        }

        public void Deactivate()
        {
            if(!IsActive)
                throw new DomainException("User is already inactive");

            IsActive = false;
            SetModifiedDate();
        }

        public void Activate()
        {
            if(IsActive)
                throw new DomainException("User is already active");

            IsActive = true;
            SetModifiedDate();
        }

        private static void validateData(string userName, string? email, string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(userName))
                throw new DomainException("UserName cannot be empty");
            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new DomainException("PhoneNumber cannot be empty");
            if (email != null && string.IsNullOrWhiteSpace(email))
                throw new DomainException("Email cannot be empty if provided");
        }

    }
}

