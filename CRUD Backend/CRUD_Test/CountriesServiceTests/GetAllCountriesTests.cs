using ServiceContracts;
using ServiceContracts.DTOS;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Test.CountriesServiceTests
{
    public class GetAllCountriesTests
    {
        private readonly ICountriesService _countriesService;

        public GetAllCountriesTests()
        {
            _countriesService = new CountriesService(null!);
        }

        #region GetAllCountries
        [Fact]
        public void GetAllCountries_ReturnsEmptyList_WhenNoCountriesAdded()
        {
            // Arrange
            // No countries added

            // Act
            var response = _countriesService.GetAllCountries();

            // Assert
            Assert.Empty(response);
        }

        [Fact]
        public void GetAllCountries_ReturnsListOfCountries_WhenCountriesAdded()
        {
            //Arrange
            List<AddCountryRequest> country_request_list = new List<AddCountryRequest>() {
                new AddCountryRequest() { CountryName = "USA" },
                new AddCountryRequest() { CountryName = "UK" }
            };

            //Act
            List<CountryResponse> countries_list_from_add_country = new List<CountryResponse>();

            foreach (AddCountryRequest country_request in country_request_list)
            {
                countries_list_from_add_country.Add(_countriesService.AddCountry(country_request));
            }

            List<CountryResponse> actualCountryResponseList = _countriesService.GetAllCountries();

            //read each element from countries_list_from_add_country
            foreach (CountryResponse expected_country in countries_list_from_add_country)
            {
                Assert.Contains(expected_country, actualCountryResponseList);
            }
        }

        #endregion
    }
}
