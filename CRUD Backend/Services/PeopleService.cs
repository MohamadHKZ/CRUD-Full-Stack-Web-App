using Entities;
using ServiceContracts;
using ServiceContracts.DTOS;
using ServiceContracts.Enums;
using Services.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class PeopleService : IPeopleService
    {
        private readonly PeopleDbContext db;
        readonly ICountriesService _countriesService;

        public PeopleService(PeopleDbContext peopleDbContext, ICountriesService countriesService)
        {
            db = peopleDbContext;
            _countriesService = countriesService;
        }

        PersonResponse convertToPersonResponse(Person person)
        {
            PersonResponse response = person.ToPersonResponse();
            response.Country = _countriesService.GetCountryById(person.CountryID)?.CountryName;
            return response;
        }

        public PersonResponse AddPerson(AddPersonRequest? request)
        {
            if (request == null)
                throw new ArgumentNullException("Request cannot be null");

            ValidationHelper.ValidateObject(request);

            Person person = request.ToPerson();

            person.PersonID = Guid.NewGuid();

            db.People.Add(person);

            db.SaveChanges();

            return convertToPersonResponse(person);
        }

        public List<PersonResponse> GetAllPeople()
        {
            return db.People.ToList().Select(c => convertToPersonResponse(c)).ToList();
        }

        public PersonResponse? GetPersonById(Guid? personId)
        {
            if (personId == null || personId == Guid.Empty)
            {
                return null;
            }

            Person? person = db.People.FirstOrDefault(x => x.PersonID == personId);

            if (person == null)
            {
                return null;
            }

            return convertToPersonResponse(person);
        }

        public List<PersonResponse> GetFilteredPersons(string searchBy, string? searchString)
        {
            List<PersonResponse> allPersons = GetAllPeople();
            List<PersonResponse> matchingPersons = allPersons;

            matchingPersons = new List<PersonResponse>(allPersons.Where((o) =>
            {
                PropertyInfo? prop = typeof(PersonResponse).GetProperty(searchBy);
                string? objValue = prop?.GetValue(o)?.ToString();
                if (String.IsNullOrEmpty(searchString) || prop == null)
                    return true;
                if (prop.PropertyType == typeof(int))
                    return string.Compare(objValue, searchString, true) == 0;
                else
                    return objValue != null ? objValue.Contains(searchString, StringComparison.OrdinalIgnoreCase) : false;
            }).ToList<PersonResponse>());

            return matchingPersons;
        }

        public List<PersonResponse> GetSortedPersons(List<PersonResponse> allPersons, string sortBy, SortOrderOptions sortOrder)
        {
            if (string.IsNullOrEmpty(sortBy))
                return allPersons;

            List<PersonResponse> sortedPersons;


            if (sortOrder == SortOrderOptions.ASC)
                sortedPersons = allPersons.OrderBy(temp =>
                {
                    var prop = typeof(PersonResponse).GetProperty(sortBy);

                    var value = prop?.GetValue(temp);

                    return value?.ToString();
                }, StringComparer.OrdinalIgnoreCase).ToList();
            else
                sortedPersons = allPersons.OrderByDescending(temp =>
                {
                    var prop = typeof(PersonResponse).GetProperty(sortBy);

                    var value = prop?.GetValue(temp);

                    return value?.ToString();
                }, StringComparer.OrdinalIgnoreCase).ToList();

            return sortedPersons;
        }

        public PersonResponse UpdatePerson(PersonUpdateRequest? personUpdateRequest)
        {
            if (personUpdateRequest == null)
                throw new ArgumentNullException(nameof(Person));
            //validation
            ValidationHelper.ValidateObject(personUpdateRequest);

            //get matching person object to update
            Person? matchingPerson = db.People.FirstOrDefault(temp => temp.PersonID == personUpdateRequest.PersonID);
            if (matchingPerson == null)
            {
                throw new ArgumentException("Given person id doesn't exist");
            }

            //update all details
            matchingPerson.PersonName = personUpdateRequest.PersonName;
            matchingPerson.Email = personUpdateRequest.Email;
            matchingPerson.DateOfBirth = personUpdateRequest.DateOfBirth;
            matchingPerson.Gender = personUpdateRequest.Gender.ToString();
            matchingPerson.CountryID = personUpdateRequest.CountryID;
            matchingPerson.Address = personUpdateRequest.Address;
            matchingPerson.ReceiveNewsLetters = personUpdateRequest.ReceiveNewsLetters;


            db.SaveChanges();

            return matchingPerson.ToPersonResponse();
        }

        public bool DeletePerson(Guid? personID)
        {
            if (personID == null)
            {
                throw new ArgumentNullException(nameof(personID));
            }

            Person? person = db.People.FirstOrDefault(temp => temp.PersonID == personID);
            if (person == null)
                return false;

            var x = db.People.Remove(person);

            db.SaveChanges();
            return true;
        }
    }
}
