using Microsoft.EntityFrameworkCore;
using PeopleDirectory.Data;
using PeopleDirectory.Models;

namespace PeopleDirectory.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly AppDbContext _context;

        public PersonRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Person>> SearchAsync(string? query, int? countryId, int? cityId)
        {
            var people = _context.People
                .Include(x => x.Country)
                .Include(x => x.City)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(query))
            {
                var lowered = query.ToLower();
                people = people.Where(x =>
                    x.FirstName.ToLower().Contains(lowered) ||
                    x.Surname.ToLower().Contains(lowered));
            }

            if (countryId.HasValue)
            {
                people = people.Where(x => x.CountryId == countryId.Value);
            }

            if (cityId.HasValue)
            {
                people = people.Where(x => x.CityId == cityId.Value);
            }

            return await people.OrderBy(x => x.FirstName).ThenBy(x => x.Surname).ToListAsync();
        }

        public async Task<List<Person>> GetAllAsync()
        {
            return await _context.People
                .Include(x => x.Country)
                .Include(x => x.City)
                .OrderBy(x => x.FirstName)
                .ToListAsync();
        }

        public async Task<Person?> GetByIdAsync(int id)
        {
            return await _context.People
                .Include(x => x.Country)
                .Include(x => x.City)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Person> AddAsync(Person person)
        {
            _context.People.Add(person);
            await _context.SaveChangesAsync();
            return await GetByIdAsync(person.Id) ?? person;
        }

        public async Task<Person?> UpdateAsync(int id, Person person)
        {
           var existing = await _context.People
          .Include(p => p.Country)
          .Include(p => p.City)
          .FirstOrDefaultAsync(p => p.Id == id);

            if (existing is null)
            {
                return null;
            }

            existing.FirstName = person.FirstName;
            existing.Surname = person.Surname;
            existing.Email = person.Email;
            existing.MobileNumber = person.MobileNumber;
            existing.Gender = person.Gender;
            existing.AddressLine = person.AddressLine;
            existing.ProfilePictureUrl = person.ProfilePictureUrl;
            existing.JobTitle = person.JobTitle;
            existing.CountryId = person.CountryId;
            existing.CityId = person.CityId;
            existing.UpdatedAtUtc = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await _context.Entry(existing).Reference(p => p.Country).LoadAsync();
            await _context.Entry(existing).Reference(p => p.City).LoadAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var person = await _context.People.FindAsync(id);

            if (person is null)
            {
                return false;
            }

            _context.People.Remove(person);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EmailExistsAsync(string email, int id = 0)
        {
            return await _context.People.AnyAsync(p => p.Email == email && p.Id != id);
        }
    }
}
