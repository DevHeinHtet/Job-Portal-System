using JobPortalSystem.Domain.Enums;
using JobPortalSystem.Domain.Primitives;

namespace JobPortalSystem.Domain.Entities
{
    public class Interview : DomainEntity
    {
        public Guid ApplicationId { get; private set; }
        public DateTime ScheduleDate { get; private set; }
        public InterviewType Type { get; private set; }
        public InterviewStatus Status { get; private set; }
        public string MeetingLink { get; private set; }
        public string Location { get; private set; }
        public InterviewOutcome Outcome { get; private set; }

        public virtual JobApplication Application { get; private set; }

        public Interview(Guid id, Guid applicationId, DateTime scheduleDate, InterviewType type, InterviewStatus status, string meetingLink, string location, InterviewOutcome outcome)
            : base(id)
        {
            ApplicationId = applicationId;
            ScheduleDate = scheduleDate;
            Type = type;
            Status = status;
            MeetingLink = meetingLink;
            Location = location;
            Outcome = outcome;
        }
    }
}