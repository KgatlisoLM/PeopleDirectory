using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeopleDirectory.Data;

namespace PeopleDirectory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LocationsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("countries")]
        public async Task<IActionResult> GetCountries()
        {
            var countries = await _context.Countries
                .OrderBy(x => x.Name)
                .Select(x => new { x.Id, x.Name })
                .ToListAsync();

            return Ok(countries);
        }

        [HttpGet("countries/{countryId:int}/cities")]
        public async Task<IActionResult> GetCitiesByCountry(int countryId)
        {
            var cities = await _context.Cities
                .Where(x => x.CountryId == countryId)
                .OrderBy(x => x.Name)
                .Select(x => new { x.Id, x.Name, x.CountryId })
                .ToListAsync();

            return Ok(cities);
        }
    }
}
