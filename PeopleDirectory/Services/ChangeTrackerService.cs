using PeopleDirectory.Dtos;
using PeopleDirectory.Models;

namespace PeopleDirectory.Services
{
    public class ChangeTrackerService
    {
        public static string BuildCreateMessage(Person person)
        {
            return
                "New person record created.\n\n" +
                $"Name: {person.FirstName} {person.Surname}\n" +
                $"Email: {person.Email}\n" +
                $"Mobile: {person.MobileNumber}\n" +
                $"Gender: {person.Gender}\n" +
                $"Address: {person.AddressLine}\n" +
                $"Job Title: {person.JobTitle}\n" +
                $"Country: {person.Country.Name}\n" +
                $"City: {person.City.Name}\n";
        }

        public static string BuildUpdateMessage(Person existing, PersonRequest request)
        {
            var changes = new List<string>();

            AddChange(changes, "First Name", existing.FirstName, request.FirstName);
            AddChange(changes, "Surname", existing.Surname, request.Surname);
            AddChange(changes, "Email", existing.Email, request.Email);
            AddChange(changes, "Mobile Number", existing.MobileNumber, request.MobileNumber);
            AddChange(changes, "Gender", existing.Gender, request.Gender);
            AddChange(changes, "Address", existing.AddressLine, request.AddressLine);
            AddChange(changes, "Profile Picture URL", existing.ProfilePictureUrl, request.ProfilePictureUrl);
            AddChange(changes, "Job Title", existing.JobTitle, request.JobTitle);
            AddChange(changes, "Country", existing.Country.Name, request.CountryName);
            AddChange(changes, "City", existing.City.Name, request.CityName);

            if (changes.Count == 0)
            {
                return "Record was submitted for update, but no field values changed.";
            }

            return $"Person record updated.\n\n Person: {existing.FirstName} {existing.Surname} ({existing.Email})\n\n" + string.Join("\n", changes);
        }

        private static void AddChange(List<string> changes, string field, string oldValue, string newValue)
        {
            if (!string.Equals(oldValue, newValue, StringComparison.Ordinal))
            {
                changes.Add($"{field}: '{oldValue}' changed to '{newValue}'");
            }
        }
    }
}
