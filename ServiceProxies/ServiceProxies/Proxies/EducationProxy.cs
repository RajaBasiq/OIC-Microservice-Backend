using Microsoft.Extensions.Logging;
using Refit;
using ServiceProxies.Abstractions;
using ServiceProxies.Dtos.EducationDtos;
using ServiceProxies.Dtos.StudentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ServiceProxies.Proxies
{
    public class EducationProxy:IEducationProxy
    {
        private readonly IEducationApi _api;
        private readonly ILogger<EducationProxy> _logger;

        public EducationProxy(IEducationApi api,
                              ILogger<EducationProxy> logger)
        {
            _api = api;
            _logger = logger;
        }

        public Task<string> CreateEducation([Body] EducationDto requestDto)
        {
            try 
            {
                _logger.LogInformation("Calling EducationService CreateEducation with name: {Name}", requestDto.name);
                return _api.CreateEducation(requestDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating education with name: {Name}", requestDto.name);
                return null;
            }
        }

        public Task<string> DeleteEducation(int id)
        {
            try
            {
                _logger.LogInformation("Calling EducationService DeleteEducation with id: {Id}", id);
                return _api.DeleteEducation(id);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting education with id: {Id}", id);
                return null;
            }
        }

        public Task<string> GetAllEducation()
        {
            try
            {
                _logger.LogInformation("Calling EducationService GetAllEducation");
                return _api.GetAllEducation();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting all education");
                return null;
            }
        }

        public Task<string> GetEducationById(int id)
        {
            try
            {
                _logger.LogInformation("Calling EducationService GetEducationById with id: {Id}", id);
                return _api.GetEducationById(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while getting education with id: {Id}", id);
                return null;
            }
        }

        public Task<string> UpdateEducation([Body] EducationDto requestDto)
        {
            try
            {
                _logger.LogInformation("Calling EducationService UpdateEducation with id: {Id} and name: {Name}", requestDto.Id, requestDto.name);
                return _api.UpdateEducation(requestDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating education with id: {Id} and name: {Name}", requestDto.Id, requestDto.name);
                return null;
            }
        }
    }
}
