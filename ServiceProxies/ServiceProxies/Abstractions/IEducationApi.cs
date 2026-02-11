using Refit;
using ServiceProxies.Dtos.EducationDtos;

namespace ServiceProxies.Abstractions
{
    public interface IEducationApi
    {
        [Get("/api/education")]
        public Task<string> GetAllEducation();
        [Get("/api/education/{id}")]
        public Task<string> GetEducationById(int id);
        [Post("/api/education")]
        public Task<string> CreateEducation([Body] EducationDto requestDto);
        [Put("/api/education")]
        public Task<string> UpdateEducation([Body] EducationDto requestDto);
        [Delete("/api/education/{id}")]
        public Task<string> DeleteEducation(int id);
    }
}
