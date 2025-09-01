using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTOS;
using Services;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
namespace CRUD_Test.CountriesServiceTests
{
    public class AddCountriesTests
    {
        private readonly ICountriesService _countriesService;

        public AddCountriesTests()
        {
            _countriesService = new CountriesService(null!);
        }

        #region AddCountry
        //it throws a null exception when no object is provided
        [Fact]
        public void AddCountry_NullObject_ThrowsArgumentNullException()
        {
            // Arrange

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => _countriesService.AddCountry(null));
        }
        // it throws argument exception when country name is null
        [Fact]
        public void AddCountry_NullCountryName_ThrowsArgumentException()
        {
            // Arrange
            var country = new AddCountryRequest { CountryName = null };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _countriesService.AddCountry(country));
        }
        // it throws argument exception when country name is is there before
        [Fact]
        public void AddCountry_DuplicateCountryName_ThrowsArgumentException()
        {
            // Arrange
            var country1 = new AddCountryRequest { CountryName = "TestCountry" };
            var country2 = new AddCountryRequest { CountryName = "TestCountry" };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => { _countriesService.AddCountry(country1); _countriesService.AddCountry(country2); });
        }
        // it adds a country when all parameters are valid and returns valid guid
        [Fact]
        public void AddCountry_ValidCountry_ReturnsValidGuid()
        {
            // Arrange
            var country = new AddCountryRequest { CountryName = "TestCountry" };

            // Act
            var response = _countriesService.AddCountry(country);
            // Assert
            Assert.True(response.CountryID != Guid.Empty);
            Assert.Contains(response, _countriesService.GetAllCountries());
        }
        #endregion        
    }
}
