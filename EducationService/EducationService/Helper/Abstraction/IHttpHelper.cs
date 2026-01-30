namespace EducationService.Helper.Abstraction
{
    public interface IHttpHelper
    {
        Task<T?> GetAsync<T>(string clientName, string url);
        Task<TResponse?> PostAsync<TRequest, TResponse>(string clientName,string url,TRequest data);
        Task<TResponse?> PutAsync<TRequest, TResponse>(string clientName,string url,TRequest data);
        Task<string> DeleteAsync<T>(string clientName, string url);
    }
}
