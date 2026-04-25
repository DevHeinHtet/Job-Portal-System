namespace JobPortalSystem.WebApp.ViewModels
{
    public class JobViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string Location => $"{City}, {State}, {Country}";
        public string Status { get; set; }
        public DateTime ExpirationDate { get; set; }
    }
}
