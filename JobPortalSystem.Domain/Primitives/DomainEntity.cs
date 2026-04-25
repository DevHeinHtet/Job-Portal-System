namespace JobPortalSystem.Domain.Primitives
{
    public abstract class DomainEntity : IEquatable<DomainEntity>
    {
        public Guid Id { get; private init; }

        protected DomainEntity(Guid id)
        {
            Id = id;
        }

        public static bool operator ==(DomainEntity first, DomainEntity second)
        {
            return first is not null && second is not null && first.Equals(second);
        }

        public static bool operator !=(DomainEntity first, DomainEntity second) => !(first == second);

        public override bool Equals(object obj)
        {
            if (obj is null)
                return false;

            if (obj.GetType() != GetType())
                return false;

            if (obj is not DomainEntity entity)
                return false;

            return entity.Id == Id;
        }

        public bool Equals(DomainEntity other)
        {
            if (other is null)
                return false;

            if (other.GetType() != GetType())
                return false;

            return other.Id == Id;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode() * 41;
        }
    }
}
