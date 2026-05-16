namespace PeopleDirectory.Models
{
    public class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string AddressLine { get; set; } = string.Empty;
        public string ProfilePictureUrl { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public int CountryId { get; set; }
        public Country? Country { get; set; }
        public int CityId { get; set; }
        public City? City { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAtUtc { get; set; }
    }
}
