using Microsoft.Extensions.Logging;
using Refit;
using ServiceProxies.Abstractions;
using ServiceProxies.Dtos.StudentDtos;

namespace ServiceProxies.Proxies
{
    public class StudentProxy : IStudentProxy
    {
        private readonly IStudentApi _api;
        private readonly ILogger<StudentProxy> _logger;

        public StudentProxy(IStudentApi api,
                              ILogger<StudentProxy> logger)
        {
            _api = api;
            _logger = logger;
        }
        public Task<string> CreateStudent([Body] StudentDto requestDto)
        {
            try
            {
                _logger.LogInformation("Calling StudentService CreateStudent with name: {Name}", requestDto.name);
                return _api.CreateStudent(requestDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating student with name: {Name}", requestDto.name);
                return null;
            }
        }

        public Task<string> DeleteStudent(int id)
        {
            try
            {
                _logger.LogInformation("Calling StudentService DeleteStudent with id: {Id}", id);
                return _api.DeleteStudent(id);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting student with id: {Id}", id);
                return null;
            }
        }

        public Task<string> GetAllStudents()
        {
            try
            {
                _logger.LogInformation("Calling StudentService GetAllStudents");
                return _api.GetAllStudents();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting all students");
                return null;
            }
        }

        public Task<string> GetStudentById(int id)
        {
            try
            {
                _logger.LogInformation("Calling StudentService GetStudentById with id: {Id}", id);
                return _api.GetStudentById(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting student with id: {Id}", id);
                return null;
            }
        }

        public Task<string> UpdateStudent([Body] StudentDto requestDto)
        {
            try
            {
                _logger.LogInformation("Calling StudentService UpdateStudent with id: {Id}", requestDto.Id);
                return _api.UpdateStudent(requestDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating student with id: {Id}", requestDto.Id);
                return null;
            }
        }
    }
}
