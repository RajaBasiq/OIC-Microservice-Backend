using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using ServiceProxies.Abstractions;
using ServiceProxies.Handlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceProxies.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServiceProxies(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddHttpContextAccessor();

            services.AddTransient<JwtForwardingHandler>();

            //-----------------------------
            // Student Service
            //-----------------------------
            services
                .AddRefitClient<IStudentApi>()
                .ConfigureHttpClient(c =>
                {
                    c.BaseAddress = new Uri(
                        configuration["Services:StudentService:BaseUrl"]!);
                })
                .AddHttpMessageHandler<JwtForwardingHandler>();


            //-----------------------------
            // Education Service
            //-----------------------------
            services
                .AddRefitClient<IEducationApi>()
                .ConfigureHttpClient(c =>
                {
                    c.BaseAddress = new Uri(
                        configuration["Services:EducationService:BaseUrl"]!);
                })
                .AddHttpMessageHandler<JwtForwardingHandler>();


            return services;
        }
    }
}
