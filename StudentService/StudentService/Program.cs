using System.Text.Json.Serialization;
using Refit;
using ServiceProxies.Abstractions;
using ServiceProxies.Proxies;

namespace StudentService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var educationBaseUrl = builder.Configuration["Services:EducationService:BaseUrl"];
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            }).ConfigureApiBehaviorOptions(options => { options.SuppressModelStateInvalidFilter = true; });
            builder.Services.AddRefitClient<IEducationApi>().ConfigureHttpClient(c =>{
                    c.BaseAddress = new Uri(educationBaseUrl);
            });
            builder.Services.AddScoped<IEducationProxy, EducationProxy>();
            var app = builder.Build();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors(x => x
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());
            app.MapControllers();
            app.Run();
        }
    }
}
