using Refit;
using ServiceProxies.Dtos.StudentDtos;

namespace ServiceProxies.Abstractions
{
    public interface IStudentProxy
    {
        public Task<string> GetAllStudents();
        public Task<string> GetStudentById(int id);
        public Task<string> CreateStudent([Body] StudentDto requestDto);
        public Task<string> UpdateStudent([Body] StudentDto requestDto);
        public Task<string> DeleteStudent(int id);

    }
}
