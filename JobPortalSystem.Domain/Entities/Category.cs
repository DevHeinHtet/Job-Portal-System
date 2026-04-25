using JobPortalSystem.Domain.Primitives;

namespace JobPortalSystem.Domain.Entities
{
    public class Category : DomainEntity
    {
        public string Name { get; private set; }
        public string Descrption { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public virtual ICollection<Job> Jobs { get; private set; }

        public Category(Guid id, string name, string descrption, DateTime createdAt)
            : base(id)
        {
            Name = name;
            Descrption = descrption;
            CreatedAt = createdAt;
        }
    }
}