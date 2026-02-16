using Microsoft.AspNetCore.Mvc;
using ServiceProxies.Abstractions;
using ServiceProxies.Dtos.EducationDtos;
using ServiceProxies.Dtos.StudentDtos;
using System.Net;

namespace StudentService.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ILogger<StudentController> _logger;
        private readonly IEducationProxy _educationProxy;

        public StudentController(ILogger<StudentController> logger, IEducationProxy educationProxy)
        {
            _logger = logger;
            _educationProxy = educationProxy;
        }
        // GET: api/students
        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            try
            {
                _logger.LogInformation("GET all students called");
                //var educations = await _educationProxy.GetAllEducation();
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
                _logger.LogInformation("GET student by id called. Id: {Id}", id);
                //var education = await _educationProxy.GetEducationById(id);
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
        public async Task<IActionResult> CreateStudent([FromBody] StudentDto requestDto)
        {
            try
            {

                _logger.LogInformation("POST create student called. Student: {Name}", requestDto.name);
                //var education = await _educationProxy.CreateEducation(new EducationDto { Id=requestDto.Id, name = requestDto.name });
                return Ok($"student create with {requestDto.name}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while creating student with name {requestDto.name}");
                return BadRequest();
            }

        }

        // PUT: api/students
        [HttpPut()]
        public async Task<IActionResult> UpdateStudent([FromBody] StudentDto requestDto)
        {
            try
            {
                _logger.LogInformation(
                    "PUT update student called. Id: {Id}, Student: {Name}",
                    requestDto.Id, requestDto.name
                );
                //var education = await _educationProxy.UpdateEducation(new EducationDto { Id = requestDto.Id, name = requestDto.name });
                return Ok($"Update student with name  {requestDto.name} called");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting student with name {name}", requestDto.name);
                return BadRequest();
            }
        }

        // DELETE: api/students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                _logger.LogInformation("DELETE student called. Id: {Id}", id);
                //var education = await _educationProxy.DeleteEducation(id);
                //await Task.Delay(6000); // use this to test BulkheadPolicy
                //return StatusCode(408, "Request took too long to complete."); use this to test CircuitBreakerPolicy, TimeoutPolicy, CircuitBreakerPolicy, RetryPolicy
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
