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
    public class AddPersonTests
    {
        private readonly IPeopleService _peopleService;


        //constructor
        public AddPersonTests()
        {
            _peopleService = new PeopleService(null!, null!);
        }


        //When we supply null value as PersonAddRequest, it should throw ArgumentNullException
        [Fact]
        public void AddPerson_NullPerson()
        {
            //Arrange
            AddPersonRequest? request = null;

            //Act
            Assert.Throws<ArgumentNullException>(() =>
            {
                _peopleService.AddPerson(request);
            });
        }


        //When we supply null value as PersonName, it should throw ArgumentException
        [Fact]
        public void AddPerson_PersonNameIsNull()
        {
            //Arrange
            AddPersonRequest? request = new AddPersonRequest() { PersonName = null };

            //Act
            Assert.Throws<ArgumentException>(() =>
            {
                _peopleService.AddPerson(request);
            });
        }

        //When we supply proper person details, it should insert the person into the persons list; and it should return an object of PersonResponse, which includes with the newly generated person id
        [Fact]
        public void AddPerson_ProperPersonDetails()
        {
            //Arrange
            CountriesService countryService = new CountriesService(null!);
            AddCountryRequest countryRequest = new AddCountryRequest() { CountryName = "Test Country" };
            Guid countryID = countryService.AddCountry(countryRequest).CountryID;
            AddPersonRequest? request = new AddPersonRequest() { PersonName = "Person name...", Email = "person@example.com", Address = "sample address", CountryID = countryID, Gender = GenderOptions.Male, DateOfBirth = DateTime.Parse("2000-01-01"), ReceiveNewsLetters = true };

            //Act
            PersonResponse person_response_from_add = _peopleService.AddPerson(request);

            List<PersonResponse> persons_list = _peopleService.GetAllPeople();

            //Assert
            Assert.True(person_response_from_add.PersonID != Guid.Empty);

            Assert.Contains(person_response_from_add, persons_list);
        }

    }
}