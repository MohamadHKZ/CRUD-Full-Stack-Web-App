using ServiceContracts;
using ServiceContracts.DTOS;
using ServiceContracts.Enums;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_Test.PeopleServiceTests
{
    public class GetPersonByIdTests
    {
        private readonly IPeopleService _peopleService = new PeopleService(null!, null!);

        // it returns null when person id is empty or null
        [Fact]
        public void GetPersonById_NullOrEmptyId_ReturnsNull()
        {
            // Arrange
            Guid? personId = null;
            Guid emptyPersonID = Guid.Empty;

            // Act
            var result = _peopleService.GetPersonById(personId);
            var result2 = _peopleService.GetPersonById(emptyPersonID);

            // Assert
            Assert.Null(result);
            Assert.Null(result2);
        }
        // it return null when Person id is not found
        [Fact]
        public void GetPersonById_NotFoundId_ReturnsNull()
        {
            // Arrange
            Guid personId = Guid.NewGuid(); // Assuming this ID does not exist in the service

            // Act
            var result = _peopleService.GetPersonById(personId);

            // Assert
            Assert.Null(result);
        }
        // it returns a valid Person response when Person id is found
        [Fact]
        public void GetPersonById_ValidId_ReturnsPersonResponse()
        {
            var countryService = new CountriesService(null!);
            AddCountryRequest countryRequest = new AddCountryRequest() { CountryName = "Test Country" };
            var countryID = countryService.AddCountry(countryRequest).CountryID;
            AddPersonRequest? request = new AddPersonRequest() { PersonName = "Person name...", Email = "person@example.com", Address = "sample address", CountryID = countryID, Gender = GenderOptions.Male, DateOfBirth = DateTime.Parse("2000-01-01"), ReceiveNewsLetters = true };
            var addedPerson = _peopleService.AddPerson(request);
            // Arrange
            var result = _peopleService.GetPersonById(addedPerson.PersonID);
            //assert
            Assert.NotNull(result);
            Assert.Equal(addedPerson, result);
        }
    }
}
