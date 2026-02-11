using Refit;
using ServiceProxies.Dtos.EducationDtos;

namespace ServiceProxies.Abstractions
{
    public interface IEducationProxy
    {
        public Task<string> GetAllEducation();
        public Task<string> GetEducationById(int id);
        public Task<string> CreateEducation([Body] EducationDto requestDto);
        public Task<string> UpdateEducation([Body] EducationDto requestDto);
        public Task<string> DeleteEducation(int id);
    }
}
