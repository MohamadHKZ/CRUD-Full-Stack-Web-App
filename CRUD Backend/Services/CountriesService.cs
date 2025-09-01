using Entities;
using ServiceContracts;
using ServiceContracts.DTOS;
using Services.Helpers;
using System.ComponentModel.DataAnnotations;

namespace Services
{
    public class CountriesService : ICountriesService
    {
        private readonly PeopleDbContext db;

        public CountriesService(PeopleDbContext peopleDbContext)
        {
            db = peopleDbContext;
        }

        public CountryResponse AddCountry(AddCountryRequest? request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("Request cant be null.");
            }

            ValidationHelper.ValidateObject(request);

            if (db.Countries.Any(c => c.CountryName == request.CountryName))
            {
                throw new ArgumentException($"Country with name {request.CountryName} already exists.");
            }

            Country countryToAdd = request.ToCountry();
            countryToAdd.CountryID = Guid.NewGuid();
            db.Countries.Add(countryToAdd);

            db.SaveChanges();

            return countryToAdd.ToCountryResponse();
        }

        public List<CountryResponse> GetAllCountries()
        {
            return db.Countries.Select(c => c.ToCountryResponse()).ToList();
        }

        public CountryResponse? GetCountryById(Guid? countryId)
        {
            if (countryId == null || countryId == Guid.Empty)
            {
                return null;
            }
            Country? country = db.Countries.FirstOrDefault(c => c.CountryID == countryId);
            return country?.ToCountryResponse();
        }
    }
}
