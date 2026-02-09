using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;
using Polly.Extensions.Http;
using ServiceProxies.Abstractions;
using ServiceProxies.Helper.Abstraction;
using ServiceProxies.Helper.Implementation;
using ServiceProxies.Proxies;

namespace ServiceProxies.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEducationProxy(
        this IServiceCollection services,
        IConfiguration config)
    {
        services.AddScoped<IHttpHelper, HttpHelper>();
        services.AddScoped<IEducationProxy, EducationProxy>();
        services.AddHttpClient("EducationService", client =>
        {
            client.BaseAddress = new Uri(config["Services:Education"]);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        });
        return services;
    }
    public static IServiceCollection AddStudentProxy(
        this IServiceCollection services,
        IConfiguration config)
    {
        services.AddScoped<IHttpHelper, HttpHelper>();
        services.AddScoped<IStudentProxy, StudentProxy>();
        services.AddHttpClient("StudentService", client =>
        {
            client.BaseAddress = new Uri(config["Services:Student"]);
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        });
        return services;
    }

    //private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    //{
    //    return HttpPolicyExtensions
    //        .HandleTransientHttpError()
    //        .WaitAndRetryAsync(3,
    //            retry => TimeSpan.FromMilliseconds(200 * retry));
    //}
}
