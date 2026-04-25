namespace JobPortalSystem.Domain.Enums
{
    public enum UserRole
    {
        Admin = 1,
        Employer = 2,
        Recruiter = 3,
        JobSeeker = 4
    }

    public enum JobStatus
    {
        Active = 1,
        Expired = 2,
        Closed = 3
    }

    public enum ApplicationStatus
    {
        Applied = 1,
        Shortlisted = 2,
        Rejected = 3,
        InterviewScheduled = 4
    }

    public enum InterviewType
    {
        Online = 1,
        Offline = 2
    }

    public enum InterviewStatus
    {
        Scheduled = 1,
        Completed = 2,
        Cancelled = 3
    }

    public enum InterviewOutcome
    {
        Pending = 1,
        Passed = 2,
        Failed = 3
    }
}