using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceProxies.Helper.Abstraction
{
    public interface IHttpHelper
    {
        Task<T?> GetAsync<T>(string clientName, string url);
        Task<TResponse?> PostAsync<TRequest, TResponse>(string clientName, string url, TRequest data);
        Task<TResponse?> PutAsync<TRequest, TResponse>(string clientName, string url, TRequest data);
        Task<string> DeleteAsync<T>(string clientName, string url);
    }
}
