namespace Inventory.Domain.Entities
{
    public abstract class AuditableEntity
    {
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        
        
        protected AuditableEntity()
        {
            CreatedDate = DateTime.UtcNow;
        }

        protected void SetModifiedDate()
        {
            ModifiedDate = DateTime.UtcNow;
        }

    }
    public abstract class BaseEntity<T> : AuditableEntity
    {
        public T Id { get; private set; } = default!;
        protected BaseEntity(T id)
        {
            Id = id;
        }
    }
}
