using Entities;
using Microsoft.AspNetCore.Mvc;
using ServiceBuisnessLogic;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace projectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController(TaskService taskService) : ControllerBase
    {
        //TaskService taskService = new TaskService();
        // GET: api/<TaskController>
        [HttpGet]
        public List<TaskToShow> Get([FromQuery] string? sortBy, string? speciality, [FromQuery] string? dateTask, [FromQuery] string? location)
        {
            return taskService.GetAllTasksFromService(sortBy, speciality, dateTask, location);
        }

        // GET api/<TaskController>/5
        [HttpGet("{id}")]
        public TaskToShow Get(int id)
        {
            return taskService.GetById(id);
        }

        // POST api/<TaskController>
        [HttpPost]
        public ActionResult Post([FromBody] TaskToAdd Task)
        {
            try 
            { 
                taskService.Add(Task);
                return Created();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT api/<TaskController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] UpdateTaskDto value)
        {
            taskService.UpdateTask(id, value);
        }

        // DELETE api/<TaskController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}

        [HttpGet("opened")]
        public IEnumerable<TaskToShow> GetOpenedTasks() 
        {
            return taskService.GetAllOpenedTasks();
        }

        [HttpPut("{id}/status")]
        public void UpdateTaskStatus(int id, [FromBody] string status)
        {
            taskService.UpdateTaskStatus(id, status);
        }
    }
}
