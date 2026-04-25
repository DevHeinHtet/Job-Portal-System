namespace JobPortalSystem.Infrastructure.Configurations
{
    public class CacheSettings
    {
        public string Type { get; set; } = "Memory"; // Memory, Redis, Distributed
        public string ConnectionString { get; set; }
        public int DefaultSlidingExpirationMinutes { get; set; } = 30;
        public int DefaultAbsoluteExpirationMinutes { get; set; } = 60;
        public string InstanceName { get; set; } = "Job_Portal_System";
    }
}