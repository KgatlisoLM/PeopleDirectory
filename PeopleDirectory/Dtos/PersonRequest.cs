using PeopleDirectory.Models;

namespace PeopleDirectory.Dtos
{
    public class PersonRequest
    {
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public string Gender { get; set; }
        public string AddressLine { get; set; }
        public string ProfilePictureUrl { get; set; }
        public string JobTitle { get; set; }
        public int CountryId { get; set; }
        public int CityId { get; set; }
        public string CountryName { get; set; }
        public string CityName { get; set; }
    }
}
