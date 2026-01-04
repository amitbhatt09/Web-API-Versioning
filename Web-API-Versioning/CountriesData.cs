using Web_API_Versioning.Models.Domain;

namespace Web_API_Versioning
{
    public class CountriesData
    {
        public static List<Country> Get()
        {
            var countries = new List<Country>
            {
                new Country { Id = 1, Name = "United States" },
                new Country { Id = 2, Name = "Canada" },
                new Country { Id = 3, Name = "Mexico" },
                new Country { Id = 4, Name = "United Kingdom" },
                new Country { Id = 5, Name = "Germany" }
            };
            return countries.Select(c => new Country
            {
                Id = c.Id,
                Name = c.Name
            }).ToList();
        }
    }
}
