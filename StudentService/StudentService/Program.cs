using Refit;
using ServiceProxies.Abstractions;
using ServiceProxies.Common;
using ServiceProxies.Proxies;
using System.Text.Json.Serialization;

namespace StudentService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            }).ConfigureApiBehaviorOptions(options => { options.SuppressModelStateInvalidFilter = true; });
            builder.Services.AddEducationProxy(
            builder.Configuration["Services:EducationService:BaseUrl"]);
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
