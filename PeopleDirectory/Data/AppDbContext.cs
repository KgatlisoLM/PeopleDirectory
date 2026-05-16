using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PeopleDirectory.Models;

namespace PeopleDirectory.Data
{
    public class AppDbContext: IdentityDbContext<AppUser>   
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Person> People { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<City> Cities { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Person>().HasIndex(x => x.Email).IsUnique();

            builder.Entity<Country>()
                .HasMany(x => x.Cities)
                .WithOne(x => x.Country)
                .HasForeignKey(x => x.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Person>()
                .HasOne(x => x.Country)
                .WithMany()
                .HasForeignKey(x => x.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Person>()
                .HasOne(x => x.City)
                .WithMany()
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Country>().HasData(
                new Country { Id = 1, Name = "South Africa" },
                new Country { Id = 2, Name = "United Kingdom" },
                new Country { Id = 3, Name = "United States" }
            );

            builder.Entity<City>().HasData(
                new City { Id = 1, Name = "Johannesburg", CountryId = 1 },
                new City { Id = 2, Name = "Cape Town", CountryId = 1 },
                new City { Id = 3, Name = "Durban", CountryId = 1 },
                new City { Id = 4, Name = "London", CountryId = 2 },
                new City { Id = 5, Name = "Manchester", CountryId = 2 },
                new City { Id = 6, Name = "New York", CountryId = 3 },
                new City { Id = 7, Name = "Austin", CountryId = 3 }
            );

            builder.Entity<Person>().HasData(
                new Person
                {
                    Id = 1,
                    FirstName = "Mark",
                    Surname = "Davids",
                    Email = "mark.davids@example.com",
                    MobileNumber = "+27 82 111 2222",
                    Gender = "Male",
                    AddressLine = "10 Main Road",
                    ProfilePictureUrl = "https://i.pravatar.cc/150?img=12",
                    JobTitle = "Project Manager",
                    CountryId = 1,
                    CityId = 1,
                    CreatedAtUtc = new DateTime(2024, 1, 1)
                },
                new Person
                {
                    Id = 2,
                    FirstName = "Mary",
                    Surname = "Smith",
                    Email = "mary.smith@example.com",
                    MobileNumber = "+44 20 1111 2222",
                    Gender = "Female",
                    AddressLine = "20 Baker Street",
                    ProfilePictureUrl = "https://i.pravatar.cc/150?img=32",
                    JobTitle = "Designer",
                    CountryId = 2,
                    CityId = 4,
                    CreatedAtUtc = new DateTime(2024, 1, 1)
                },
                new Person
                {
                    Id = 3,
                    FirstName = "Thabo",
                    Surname = "Mokoena",
                    Email = "thabo.mokoena@example.com",
                    MobileNumber = "+27 83 333 4444",
                    Gender = "Male",
                    AddressLine = "5 Rosebank Avenue",
                    ProfilePictureUrl = "https://i.pravatar.cc/150?img=15",
                    JobTitle = "Developer",
                    CountryId = 1,
                    CityId = 2,
                    CreatedAtUtc = new DateTime(2024, 1, 1)
                }
            );
        }
    }
}
