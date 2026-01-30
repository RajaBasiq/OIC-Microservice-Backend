using EducationService.Helper.Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EducationService.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class EducationController : ControllerBase
    {
        private readonly ILogger<EducationController> _logger;
        private readonly IHttpHelper _httpHelper;
        public EducationController(ILogger<EducationController> logger, IHttpHelper httpHelper)
        {
            _logger = logger;
            _httpHelper = httpHelper;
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
        public async Task<IActionResult> GetEducationById(int id)
        {
            try
            {
                var student =await _httpHelper.GetAsync<string>("StudentService", $"api/student/{id}");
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
        public async Task<IActionResult> CreateEducation([FromBody] string name)
        {
            try
            {
                var result = await _httpHelper.PostAsync<string,string>("StudentService", $"api/student",name);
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
        public async Task<IActionResult> UpdateEducation(int id, [FromBody] string name)
        {
            try
            {
                var result = await _httpHelper.PutAsync<string, string>("StudentService", $"api/student/{id}", name);
                _logger.LogInformation("PUT update education called. Id: {Id}, Education: {Name}",id, name);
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
        public async Task<IActionResult> DeleteEducation(int id)
        {
            try
            {
                var result = await _httpHelper.DeleteAsync<string>("StudentService", $"api/student/{id}");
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
