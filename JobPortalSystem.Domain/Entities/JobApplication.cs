using JobPortalSystem.Domain.Enums;
using JobPortalSystem.Domain.Primitives;

namespace JobPortalSystem.Domain.Entities
{
    public class JobApplication : DomainEntity
    {
        public Guid JobId { get; private set; }
        public Guid JobSeekerId { get; private set; }
        public string ResumePath { get; private set; }
        public ApplicationStatus Status { get; private set; }
        public DateTime AppliedDate { get; private set; }

        public virtual Job Job { get; private set; }
        public virtual User JobSeeker { get; private set; }
        public virtual Interview Interview { get; private set; }

        public JobApplication(Guid id, Guid jobId, Guid jobSeekerId, string resumePath, ApplicationStatus status, DateTime appliedDate)
            : base(id)
        {
            JobId = jobId;
            JobSeekerId = jobSeekerId;
            ResumePath = resumePath;
            Status = status;
            AppliedDate = appliedDate;
        }
    }
}