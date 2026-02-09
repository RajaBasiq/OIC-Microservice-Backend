namespace ServiceProxies.Abstractions
{
    public interface IEducationProxy
    {
        public Task<string> GetAllEducation();
        public Task<string> GetEducationById(int id);
        public Task<string> CreateEducation(string name);
        public Task<string> UpdateEducation(int id, string name);
        public Task<string> DeleteEducation(int id);
    }
}
