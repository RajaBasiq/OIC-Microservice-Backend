using Microsoft.Extensions.Logging;
using ServiceProxies.Abstractions;
using ServiceProxies.Helper.Abstraction;
using ServiceProxies.Models;
using System.Net.Http.Json;

namespace ServiceProxies.Proxies
{
    public class EducationProxy: IEducationProxy
    {
        private readonly ILogger<EducationProxy> _logger;
        private readonly IHttpHelper _httpHelper;
        public EducationProxy(
            ILogger<EducationProxy> logger, IHttpHelper httpHelper)
        {
            _logger = logger;
            _httpHelper = httpHelper;
        }

        public async Task<string> CreateEducation(string name)
        {
            try 
            {
                var education= await _httpHelper.PostAsync<string, string>("EducationService", "api/education", name);
                return education;
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Proxy exception");
                return null;
            }
        }

        public async Task<string> DeleteEducation(int id)
        {
            try
            {
                var response = await _httpHelper.DeleteAsync<string>("EducationService", $"api/education/{id}");
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Proxy exception");
                return null;
            }
        }

        public async Task<string> GetAllEducation()
        {
            try
            {
                var educations = await _httpHelper.GetAsync<string>("EducationService", "api/education");
                return educations;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Proxy exception");
                return null;
            }
        }

        public async Task<string> GetEducationById(int id)
        {
            try
            {
                var education =await _httpHelper.GetAsync<string>("EducationService", $"api/education/{id}");
                return education;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Proxy exception");
                return null;
            }
        }

        public async Task<string> UpdateEducation(int id, string name)
        {
            try
            {
                var response = await _httpHelper.PutAsync<string, string>("EducationService", $"api/education/{id}", name);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Proxy exception");
                return null;
            }
        }
    }
}
