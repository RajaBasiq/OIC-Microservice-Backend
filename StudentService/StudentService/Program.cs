using StudentService.Helper.Abstraction;
using StudentService.Helper.Implementation;
using System.ComponentModel.Design;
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
            builder.Services.AddHttpClient("EducationService", client =>
            {
                client.BaseAddress = new Uri("https://localhost:7118/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");
            });
            builder.Services.AddScoped<IHttpHelper, HttpHelper>();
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
