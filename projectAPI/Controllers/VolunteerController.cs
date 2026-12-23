using Entities;
using Microsoft.AspNetCore.Mvc;
using ServiceBuisnessLogic;

namespace projectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VolunteerController(VolunteerService volunteerService) : ControllerBase
    {
        // GET: api/<TaskController>
        [HttpGet]
        public List<VolunteerToShow> Get([FromQuery] string? sortBy)
        {
            return volunteerService.GetAllVolunteersFromService(sortBy);
        }

        // GET api/<TaskController>/5
        [HttpGet("{id}")]
        public VolunteerToShow Get(int id)
        {
            return volunteerService.GetById(id);
        }

        // POST api/<TaskController>
        [HttpPost]
        public ActionResult Post([FromBody] VolunteerToAdd volunteer)
        {
            try
            {
                volunteerService.AddVolunteer(volunteer);
                return Created();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //PUT api/<TaskController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] VolunteerToUpdate vtu)
        {
            volunteerService.UpdateVolunteer(id, vtu);
        }

        //להוסיף עדכון של רשימת התמחויות

        [HttpPut("{id}/specialities")]
        public void Put(int id, [FromBody] string spec)
        {
            volunteerService.UpdateVolunteerSpec(id, spec);
        }

        // DELETE api/<TaskController>/5
        [HttpDelete]
        public void Delete()
        {
        }
    }

}
