using Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTOS;
using Services;
namespace CRUD.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly IPeopleService _peopleService;
        public PersonController(IPeopleService peopleService)
        {
            _peopleService = peopleService;
        }
        [HttpGet]
        public ActionResult<List<PersonResponse>> GetAllPeople()
        {
            return _peopleService.GetAllPeople();
        }

        [HttpGet("{id}")]
        public ActionResult<PersonResponse> GetPersonById([FromRoute] Guid id)
        {
            var person = _peopleService.GetPersonById(id);
            if (person == null)
            {
                return NotFound();
            }
            return person;
        }

        [HttpPost]
        public ActionResult<PersonResponse> AddPerson(AddPersonRequest? request)
        {
            if (request == null)
            {
                return BadRequest("Invalid person data.");
            }
            var person = _peopleService.AddPerson(request);
            return CreatedAtAction(nameof(GetPersonById), new { id = person.PersonID }, person);
        }

        [HttpPut]
        public ActionResult<PersonResponse> UpdatePerson(PersonUpdateRequest? request)
        {
            if (request == null)
            {
                return BadRequest("Invalid person data.");
            }
            var person = _peopleService.UpdatePerson(request);
            if (person == null)
            {
                return NotFound();
            }
            return person;
        }

        [HttpDelete("{id}")]
        public ActionResult DeletePerson(Guid id)
        {
            var result = _peopleService.DeletePerson(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
