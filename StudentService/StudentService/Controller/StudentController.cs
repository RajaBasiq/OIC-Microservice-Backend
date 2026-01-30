using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentService.Helper.Abstraction;
using System.ComponentModel.Design;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace StudentService.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ILogger<StudentController> _logger;
        private readonly IHttpHelper _httpHelper;
        public StudentController(ILogger<StudentController> logger,IHttpHelper httpHelper)
        {
            _logger = logger;
            _httpHelper = httpHelper;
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
        public async Task<IActionResult> GetStudentById(int id)
        {
            try
            {
                //var education =await _httpHelper.GetAsync<string>("EducationService", $"api/education/{id}");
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
        public async Task<IActionResult> CreateStudent([FromBody] string name)
        {
            try
            {
                //var result = await _httpHelper.PostAsync<string,string>("EducationService", $"api/education",name);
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
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] string name)
        {
            try
            {
                //var result= await _httpHelper.PutAsync<string,string>("EducationService", $"api/education/{id}", name);
                _logger.LogInformation("PUT update student called. Id: {Id}, Student: {Name}",id, name);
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
        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                //var result = await _httpHelper.DeleteAsync<string>("EducationService", $"api/education/{id}");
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
