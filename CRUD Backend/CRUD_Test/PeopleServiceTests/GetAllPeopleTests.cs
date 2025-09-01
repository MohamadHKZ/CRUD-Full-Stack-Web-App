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
    public class GetAllPeopleTests
    {
        private readonly IPeopleService _peopleService = new PeopleService(null!, null!);

        [Fact]
        public void GetAllPeople_ReturnsEmptyList_WhenNoPeopleAdded()
        {
            // Arrange
            // No People added
            // Act
            var response = _peopleService.GetAllPeople();

            // Assert
            Assert.Empty(response);
        }

        [Fact]
        public void GetAllPeople_ReturnsListOfPeople_WhenPeopleAdded()
        {
            //Arrange
            CountriesService countryService = new CountriesService(null!);
            AddCountryRequest countryRequest = new AddCountryRequest() { CountryName = "Test Country" };
            Guid countryID = countryService.AddCountry(countryRequest).CountryID;

            List<AddPersonRequest> person_request_list = new List<AddPersonRequest>() {
                new AddPersonRequest() { PersonName = "Person name...", Email = "person@example.com", Address = "sample address", CountryID = countryID, Gender = GenderOptions.Male, DateOfBirth = DateTime.Parse("2000-01-01"), ReceiveNewsLetters = true },
                new AddPersonRequest() { PersonName = "Person name...", Email = "person@example.com", Address = "sample address", CountryID = countryID, Gender = GenderOptions.Male, DateOfBirth = DateTime.Parse("2000-01-01"), ReceiveNewsLetters = true }
            };

            //Act
            List<PersonResponse> People_list_from_add_person = new List<PersonResponse>();

            foreach (AddPersonRequest person_request in person_request_list)
            {
                People_list_from_add_person.Add(_peopleService.AddPerson(person_request));
            }

            List<PersonResponse> actualPersonResponseList = _peopleService.GetAllPeople();

            //read each element from People_list_from_add_country
            foreach (PersonResponse expected_person in People_list_from_add_person)
            {
                Assert.Contains(expected_person, actualPersonResponseList);
            }
        }

    }
}
