using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceBuisnessLogic;

namespace projectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignmentsController (AssignmentService assignmentService) : ControllerBase
    {
        // GET: api/<TaskController>
        [HttpGet]
        public List<AssignmentToShow> Get([FromQuery] string? sortBy)
        {
            return assignmentService.GetAllAssignmentsFromService(sortBy);
        }

        // GET api/<TaskController>/5
        [HttpGet("{id}")]
        public AssignmentToShow Get(int idV, int idT)
        {
            return assignmentService.GetById(idV, idT);
        }

        // POST api/<TaskController>
        [HttpPost]
        public ActionResult Post([FromBody] AssignmentToAdd assignmentToAdd)
        {
            try
            {
                assignmentService.AddAssignment(assignmentToAdd);
                return Created();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //PUT api/<TaskController>/5
        [HttpPut("{id}")]
        public void Put(int idV, int idT, [FromBody] AssignmentToUpdate assignmentToUpdate)
        {
            assignmentService.UpdateAssignment(idV, idT, assignmentToUpdate);
        }

        // DELETE api/<TaskController>/5
        //[HttpDelete]
        //public void Delete()
        //{
        //    assignmentService.DeleteAllAssignments();
        //}
    }
}