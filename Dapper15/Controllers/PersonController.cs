using DapperDemoData.Models;
using DapperDemoData.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.WebSockets;

namespace Dapper15.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : Controller
    {
        private readonly IPersonRepository _personRepository;
        public PersonController(IPersonRepository person)
        {
            _personRepository = person;
        }

        //get people method 
        [HttpGet]
        public async Task<IEnumerable<Person>> Get()
        {
            //before getting the value check whether the id exists in the database 
            //var exists = await _personRepository.GetPersonById(id);
            //if (exists is null)
            //{
            //    return NotFound();
            //}
            //here we are returning all the people from the database therefore using a ienumberable of person
            var results = await _personRepository.GetPeople();
            return results;
        }



        //get person by id method
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
           
            //here we are returning a single person object based on the provided id
            var data = await _personRepository.GetPersonById(id);
            if (data is null)
            {
                return NotFound($"The id {id} is not found in the database");
            }
            return Ok(data);
        }



        //add person method
        [HttpPost]  //new data
        public async Task<IActionResult> Post(Person person)
        {
            //before adding check whether the id exists in the database
            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid Data");
            }
            var result = await _personRepository.AddPerson(person);
            if (!result)
            {
                return BadRequest("Could not save the data some error occured");
            }
            return Ok("The data is successfully added to the database");
        }



        //update person method
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id,[FromBody] Person person)
        {
            //before updating check whether the id exists in the database
            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid Data");
            }
            var result = await _personRepository.GetPersonById(id);
            if (result is null)
            {
                return BadRequest("Could not found the data");
            }
            person.Id = id; //ensuring that the id from the url is assigned to the newPerson object
            var data=await _personRepository.UpdatePerson(person);
            if (!data)
            {
                return BadRequest("Could not update the data some error occured");
            }
            return Ok("The data is successfully added to database");
        }



        //delete person method
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            //here first we have to ensure that the person with the provided id exists in the database before we perform the delete operation
            var data =await _personRepository.GetPersonById(id);
            if (data is null)
            {
                return BadRequest("Could not found the user to delete");
            }

            var result = await _personRepository.DeletePerson(id);
            if (!result)
            {
                return BadRequest("Could not delete the data some error occured");
            }
            return Ok("The data has been successfully deleted from the database");
        }
    }
}

