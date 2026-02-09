using Microsoft.Extensions.Logging;
using ServiceProxies.Abstractions;
using ServiceProxies.Helper.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceProxies.Proxies
{
    public class StudentProxy : IStudentProxy
    {
        private readonly ILogger<StudentProxy> _logger;
        private readonly IHttpHelper _httpHelper;
        public StudentProxy(
            ILogger<StudentProxy> logger, IHttpHelper httpHelper)
        {
            _logger = logger;
            _httpHelper = httpHelper;
        }

        public async Task<string> CreateStudent(string name)
        {
            try
            {
                var student = await _httpHelper.PostAsync<string, string>("StudentService", "api/student", name);
                return student;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Proxy exception");
                return null;
            }
        }

        public async Task<string> DeleteStudent(int id)
        {
            try 
            {
                var response = await _httpHelper.DeleteAsync<string>("StudentService", $"api/student/{id}");
                return response;
            } 
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Proxy exception");
                return null;
            }
        }

        public async Task<string> GetAllStudents()
        {
            try
            {
                var students = await _httpHelper.GetAsync<string>("StudentService", "api/student");
                return students;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Proxy exception");
                return null;
            }
        }

        public async Task<string> GetStudentById(int id)
        {
            try
            {
                var student = await _httpHelper.GetAsync<string>("StudentService", $"api/student/{id}");
                return student;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Proxy exception");
                return null;
            }
        }

        public async Task<string> UpdateStudent(int id, string name)
        {
            try
            {
                var student = await _httpHelper.PutAsync<string, string>("StudentService", $"api/student/{id}", name);
                return student;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Proxy exception");
                return null;
            }
        }
    }
}
