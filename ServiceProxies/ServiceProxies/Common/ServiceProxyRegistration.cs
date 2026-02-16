using Microsoft.Extensions.DependencyInjection;
using Refit;
using ServiceProxies.Abstractions;

namespace ServiceProxies.Common
{
    public static class ServiceProxyRegistration
    {
        public static IHttpClientBuilder AddEducationProxy(
            this IServiceCollection services,
            string baseUrl)
        {
            return services
                .AddRefitClient<IEducationApi>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseUrl))
                .AddPolicyHandler(PollyPolicies.StandardPolicy());
        }

        public static IHttpClientBuilder AddStudentProxy(
            this IServiceCollection services,
            string baseUrl)
        {
            return services
                .AddRefitClient<IStudentApi>()
                .ConfigureHttpClient(c => c.BaseAddress = new Uri(baseUrl))
                .AddPolicyHandler(PollyPolicies.StandardPolicy());
        }
    }
}
