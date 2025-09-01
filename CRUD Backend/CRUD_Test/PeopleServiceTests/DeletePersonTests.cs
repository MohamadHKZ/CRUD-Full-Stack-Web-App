using ServiceContracts;
using ServiceContracts.DTOS;
using ServiceContracts.Enums;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;

namespace CRUD_Test.PeopleServiceTests
{
    public class DeletePersonTests
    {
        private readonly IPeopleService _peopleService;
        private readonly ICountriesService _countriesService;
        private readonly ITestOutputHelper _testOutputHelper;

        //constructor
        public DeletePersonTests(ITestOutputHelper testOutputHelper)
        {
            _peopleService = new PeopleService(null!, null!);
            _countriesService = new CountriesService(null!);
            _testOutputHelper = testOutputHelper;
        }

        //If you supply an valid PersonID, it should return true
        [Fact]
        public void DeletePerson_ValidPersonID()
        {
            //Arrange
            AddCountryRequest country_add_request = new AddCountryRequest() { CountryName = "USA" };
            CountryResponse country_response_from_add = _countriesService.AddCountry(country_add_request);

            AddPersonRequest person_add_request = new AddPersonRequest() { PersonName = "Jones", Address = "address", CountryID = country_response_from_add.CountryID, DateOfBirth = Convert.ToDateTime("2010-01-01"), Email = "jones@example.com", Gender = GenderOptions.Male, ReceiveNewsLetters = true };

            PersonResponse person_response_from_add = _peopleService.AddPerson(person_add_request);


            //Act
            bool isDeleted = _peopleService.DeletePerson(person_response_from_add.PersonID);

            //Assert
            Assert.True(isDeleted);
        }


        //If you supply an invalid PersonID, it should return false
        [Fact]
        public void DeletePerson_InvalidPersonID()
        {
            //Act
            bool isDeleted = _peopleService.DeletePerson(Guid.NewGuid());

            //Assert
            Assert.False(isDeleted);
        }


    }
}
