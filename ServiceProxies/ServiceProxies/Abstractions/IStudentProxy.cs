namespace ServiceProxies.Abstractions
{
    public interface IStudentProxy
    {
        public Task<string> GetAllStudents();
        public Task<string> GetStudentById(int id);
        public Task<string> CreateStudent(string name);
        public Task<string> UpdateStudent(int id, string name);
        public Task<string> DeleteStudent(int id);
    }
}
