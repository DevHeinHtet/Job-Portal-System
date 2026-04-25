using JobPortalSystem.Domain.Enums;
using JobPortalSystem.Domain.Primitives;
using JobPortalSystem.Domain.ValueObjects;

namespace JobPortalSystem.Domain.Entities
{
    public class Job : DomainEntity
    {
        public Guid EmployerId { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public Location Location { get; private set; }
        public JobStatus Status { get; private set; }
        public DateTime ExpirationDate { get; private set; }

        public virtual User Employer { get; private set; }
        public virtual ICollection<Category> Categories { get; private set; }
        public virtual ICollection<JobApplication> Applications { get; private set; }

        public Job(Guid id) : base(id)
        {

        }

        public Job(Guid id, Guid employerId, string title, string description, Location location, JobStatus status, DateTime expirationDate)
            : base(id)
        {
            EmployerId = employerId;
            Title = title;
            Description = description;
            Location = location;
            Status = status;
            ExpirationDate = expirationDate;
        }

        public static Job Create(Guid employerId, string title, string description, Location location, DateTime expirationDate)
        {
            return new Job(
                Guid.NewGuid(),
                employerId,
                title,
                description,
                location,
                JobStatus.Active,
                expirationDate
            );
        }
    }
}