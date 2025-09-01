using ServiceContracts.DTOS;

namespace ServiceContracts
{
    public interface ICountriesService
    {
        CountryResponse AddCountry(AddCountryRequest? request);

        List<CountryResponse> GetAllCountries();

        CountryResponse? GetCountryById(Guid? countryId);
    }
}
