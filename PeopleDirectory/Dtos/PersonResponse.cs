namespace PeopleDirectory.Dtos
{
    public class PersonResponse
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public string FullName => $"{FirstName} {Surname}";
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public string Gender { get; set; }
        public string AddressLine { get; set; }
        public string ProfilePictureUrl { get; set; }
        public string JobTitle { get; set; }
        public int CountryId { get; set; }
        public string Country { get; set; }
        public int CityId { get; set; }
        public string City { get; set; }
    }
}
