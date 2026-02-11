using Refit;
using ServiceProxies.Dtos.StudentDtos;

namespace ServiceProxies.Abstractions
{
    public interface IStudentApi
    {
        [Get("/api/student")]
        public Task<string> GetAllStudents();
        [Get("/api/student/{id}")]
        public Task<string> GetStudentById(int id);
        [Post("/api/student")]
        public Task<string> CreateStudent([Body] StudentDto requestDto);
        [Put("/api/student")]
        public Task<string> UpdateStudent([Body] StudentDto requestDto);
        [Delete("/api/student/{id}")]
        public Task<string> DeleteStudent(int id);

    }
}
