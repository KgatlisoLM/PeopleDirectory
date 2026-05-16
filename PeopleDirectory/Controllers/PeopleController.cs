using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PeopleDirectory.Dtos;
using PeopleDirectory.Models;
using PeopleDirectory.Repositories;
using PeopleDirectory.Services;

namespace PeopleDirectory.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        private readonly IPersonRepository _repository;
        private readonly IEmailService _emailService;

        public PeopleController(IPersonRepository repository, IEmailService emailService)
        {
            _repository = repository;
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var people = await _repository.GetAllAsync();
            return Ok(people.Select(MapToResponse));
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? query, [FromQuery] int? countryId, [FromQuery] int? cityId)
        {
            var people = await _repository.SearchAsync(query, countryId, cityId);
            return Ok(people.Select(MapToResponse));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var person = await _repository.GetByIdAsync(id);

            if (person is null)
            {
                return NotFound();
            }

            return Ok(MapToResponse(person));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(PersonRequest request)
        {
            var emailExists = await _repository.EmailExistsAsync(request.Email);
            if (emailExists)
                return Conflict("A person with this email address already exists.");

            var person = MapToEntity(request);
            var created = await _repository.AddAsync(person);
            await _emailService.SendRecordChangedEmailAsync(
                "People Directory: Record Created",
                ChangeTrackerService.BuildCreateMessage(created));
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, MapToResponse(created));
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, PersonRequest request)
        {
            var existing = await _repository.GetByIdAsync(id);

            if (existing is null)
            {
                return NotFound();
            }

            var emailExists = await _repository.EmailExistsAsync(request.Email, id);
               if (emailExists)
            return Conflict("A person with this email address already exists.");

            var changeMessage = ChangeTrackerService.BuildUpdateMessage(existing, request);
            var updated = await _repository.UpdateAsync(id, MapToEntity(request));

            await _emailService.SendRecordChangedEmailAsync(
                "People Directory: Record Updated",
                changeMessage);

            return Ok(MapToResponse(updated!));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        private static Person MapToEntity(PersonRequest request)
        {
            return new Person
            {
                FirstName = request.FirstName,
                Surname = request.Surname,
                Email = request.Email,
                MobileNumber = request.MobileNumber,
                Gender = request.Gender,
                AddressLine = request.AddressLine,
                ProfilePictureUrl = request.ProfilePictureUrl,
                JobTitle = request.JobTitle,
                CountryId = request.CountryId,
                CityId = request.CityId,
            };
        }

        private static PersonResponse MapToResponse(Person person)
        {
            return new PersonResponse
            {
                Id = person.Id,
                FirstName = person.FirstName,
                Surname = person.Surname,
                Email = person.Email,
                MobileNumber = person.MobileNumber,
                Gender = person.Gender,
                AddressLine = person.AddressLine,
                ProfilePictureUrl = person.ProfilePictureUrl,
                JobTitle = person.JobTitle,
                CountryId = person.CountryId,
                Country = person.Country?.Name ?? string.Empty,
                CityId = person.CityId,
                City = person.City?.Name ?? string.Empty
            };
        }
    }
}
