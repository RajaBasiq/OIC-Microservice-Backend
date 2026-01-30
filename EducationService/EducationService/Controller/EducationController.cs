using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EducationService.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class EducationController : ControllerBase
    {
        private readonly ILogger<EducationController> _logger;
        public EducationController(ILogger<EducationController> logger)
        {
            _logger = logger;
        }
        // GET: api/education
        [HttpGet]
        public IActionResult GetAllEducation()
        {
            try
            {
                _logger.LogInformation("GET all education called");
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
        public IActionResult GetEducationById(int id)
        {
            try
            {
                _logger.LogInformation("GET education by id called. Id: {Id}", id);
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
        public IActionResult CreateEducation([FromBody] string name)
        {
            try
            {

                _logger.LogInformation("POST create education called. Education: {Name}", name);
                return Ok($"education create with {name}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while creating education with name {name}");
                return BadRequest();
            }

        }

        // PUT: api/education/5
        [HttpPut("{id}")]
        public IActionResult UpdateEducation(int id, [FromBody] string name)
        {
            try
            {
                _logger.LogInformation(
                    "PUT update education called. Id: {Id}, Education: {Name}",
                    id, name
                );
                return Ok($"Update education with name  {name} called");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting education with name {name}", name);
                return BadRequest();
            }
        }

        // DELETE: api/education/5
        [HttpDelete("{id}")]
        public IActionResult DeleteEducation(int id)
        {
            try
            {
                _logger.LogInformation("DELETE education called. Id: {Id}", id);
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
