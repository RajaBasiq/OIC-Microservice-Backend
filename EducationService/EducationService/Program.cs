using Refit;
using ServiceProxies.Abstractions;
using ServiceProxies.Proxies;
using System.Text.Json.Serialization;

namespace EducationService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var studentBaseUrl = builder.Configuration["Services:StudentService:BaseUrl"];
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            }).ConfigureApiBehaviorOptions(options => { options.SuppressModelStateInvalidFilter = true; });
            builder.Services.AddRefitClient<IStudentApi>().ConfigureHttpClient(c => {
                c.BaseAddress = new Uri(studentBaseUrl);
            });
            builder.Services.AddScoped<IStudentProxy, StudentProxy>();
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
