using Microsoft.AspNetCore.Mvc;
using Refit;
using ServiceProxies.Abstractions;
using ServiceProxies.Dtos.EducationDtos;
using ServiceProxies.Dtos.StudentDtos;
using AuthorizeAttribute = Microsoft.AspNetCore.Authorization.AuthorizeAttribute;



namespace EducationService.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class EducationController : ControllerBase
    {
        private readonly ILogger<EducationController> _logger;
        private readonly IStudentProxy _studentProxy;

        public EducationController(ILogger<EducationController> logger, IStudentProxy studentProxy)
        {
            _logger = logger;
            _studentProxy = studentProxy;
        }
        // GET: api/education
        [HttpGet]
        public async Task<IActionResult> GetAllEducation()
        {
            try
            {
                _logger.LogInformation("GET all education called");
                var student = await _studentProxy.GetAllStudents();
                return Ok("Get all education called");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting all education");
                return BadRequest();
            }
        }
        // GET: api/education/5
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetEducationById(int id)
        {
            try
            {
                _logger.LogInformation("GET education by id called. Id: {Id}", id);
                var student = await _studentProxy.GetStudentById(id);
                return Ok($"Get education with id {id} called");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting education with id {Id}", id);
                return BadRequest();
            }
        }
        // POST: api/education
        [HttpPost]
        public async Task<IActionResult> CreateEducation([FromBody] EducationDto requestDto)
        {
            try
            {

                _logger.LogInformation("POST create education called. Education: {Name}", requestDto.name);
                var student = await _studentProxy.CreateStudent(new StudentDto { Id = requestDto.Id, name = requestDto.name });
                return Ok($"education create with {requestDto.name}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while creating education with name {requestDto.name}");
                return BadRequest();
            }

        }

        // PUT: api/education
        [HttpPut()]
        public async Task<IActionResult> UpdateEducation([FromBody] EducationDto requestDto)
        {
            try
            {
                _logger.LogInformation(
                    "PUT update education called. Id: {Id}, Education: {Name}",
                    requestDto.Id, requestDto.name
                );
                var student = await _studentProxy.UpdateStudent(new StudentDto {Id = requestDto.Id, name = requestDto.name });
                return Ok($"Update education with name  {requestDto.name} called");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting education with name {name}", requestDto.name);
                return BadRequest();
            }
        }

        // DELETE: api/education/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEducation(int id)
        {
            try
            {
                _logger.LogInformation("DELETE education called. Id: {Id}", id);
                var student = await _studentProxy.DeleteStudent(id);
                return Ok($"Delete education with id {id} called");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting education with id {id}", id);
                return BadRequest();
            }

        }
    }
}
