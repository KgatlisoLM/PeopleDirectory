using PeopleDirectory.Models;

namespace PeopleDirectory.Services
{
    public interface IJwtTokenService
    {
        string GenerateToken(AppUser user, IList<string> roles);
    }
}
