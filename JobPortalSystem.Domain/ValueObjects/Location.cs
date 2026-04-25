namespace JobPortalSystem.Domain.ValueObjects
{
    public class Location
    {
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }

        public Location(string city, string state, string country)
        {
            City = city;
            State = state;
            Country = country;
        }

        public override string ToString() => $"{City}, {State}, {Country}";
    }
}