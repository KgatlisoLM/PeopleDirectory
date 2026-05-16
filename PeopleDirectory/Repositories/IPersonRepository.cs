using PeopleDirectory.Models;

namespace PeopleDirectory.Repositories
{
    public interface IPersonRepository
    {
        Task<List<Person>> SearchAsync(string? query, int? countryId, int? cityId);
        Task<List<Person>> GetAllAsync();
        Task<Person?> GetByIdAsync(int id);
        Task<Person> AddAsync(Person person);
        Task<Person?> UpdateAsync(int id, Person person);
        Task<bool> DeleteAsync(int id);
        Task<bool> EmailExistsAsync(string email, int id = 0);
    }
}
