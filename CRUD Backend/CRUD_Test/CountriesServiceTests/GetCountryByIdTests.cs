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
    public class GetCountryByIdTests
    {
        private readonly ICountriesService _countriesService;

        public GetCountryByIdTests()
        {
            _countriesService = new CountriesService(null!);
        }

        // it returns null when country id is empty or null
        [Fact]
        public void GetCountryById_NullOrEmptyId_ReturnsNull()
        {
            // Arrange
            Guid? countryId = null;
            Guid emptyCountryID = Guid.Empty;
            // Act
            var result = _countriesService.GetCountryById(countryId);
            var result2 = _countriesService.GetCountryById(emptyCountryID);
            // Assert
            Assert.Null(result);
            Assert.Null(result2);
        }
        // it return null when country id is not found
        [Fact]
        public void GetCountryById_NotFoundId_ReturnsNull()
        {
            // Arrange
            Guid countryId = Guid.NewGuid(); // Assuming this ID does not exist in the service
            // Act
            var result = _countriesService.GetCountryById(countryId);
            // Assert
            Assert.Null(result);
        }
        // it returns a valid country response when country id is found
        [Fact]
        public void GetCountryById_ValidId_ReturnsCountryResponse()
        {
            // Arrange
            var country = new AddCountryRequest { CountryName = "TestCountry" };
            var addedCountry = _countriesService.AddCountry(country);
            // Act
            var result = _countriesService.GetCountryById(addedCountry.CountryID);
            // Assert
            Assert.NotNull(result);
            Assert.Equal(addedCountry, result);
        }
    }
}
