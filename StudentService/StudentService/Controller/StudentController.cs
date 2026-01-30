using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace StudentService.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ILogger<StudentController> _logger;
        public StudentController(ILogger<StudentController> logger)
        {
            _logger = logger;
        }
        // GET: api/students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            try
            {
                _logger.LogInformation("GET all students called");
                return Ok("Get all students called");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting all students");
                return BadRequest();
            }
        }
        // GET: api/students/5
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            try
            {
                _logger.LogInformation("GET student by id called. Id: {Id}", id);
                return Ok($"Get student with id {id} called");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting student with id {Id}", id);
                return BadRequest();
            }
        }
        // POST: api/students
        [HttpPost]
        public IActionResult CreateStudent([FromBody] string name)
        {
            try
            {

                _logger.LogInformation("POST create student called. Student: {Name}", name);
                return Ok($"student create with {name}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while creating student with name {name}");
                return BadRequest();
            }

        }

        // PUT: api/students/5
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, [FromBody] string name)
        {
            try
            {
                _logger.LogInformation(
                    "PUT update student called. Id: {Id}, Student: {Name}",
                    id, name
                );
                return Ok($"Update student with name  {name} called");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting student with name {name}", name);
                return BadRequest();
            }
        }

        // DELETE: api/students/5
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            try
            {
                _logger.LogInformation("DELETE student called. Id: {Id}", id);
                return Ok($"Delete student with id {id} called");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting student with id {id}", id);
                return BadRequest();
            }

        }
    }
}
