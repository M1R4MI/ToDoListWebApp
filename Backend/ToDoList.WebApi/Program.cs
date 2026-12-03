using DotNetEnv;
using ToDoList.WebApi.Extensions;

namespace ToDoList.WebApi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            Env.NoClobber().TraversePath().Load();
            var builder = WebApplication.CreateBuilder(args);
            builder.Host.ConfigureApplication();

            builder.Services.AddApplicationServices(builder.Configuration);
            var app = builder.Build();

            if (app.Environment.EnvironmentName == "Local")
            {
                // TODOD: Add a swagger for manual testing of the backend
            }
            else
            {
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            // app.UseAuthentication();
            // app.UseAuthorization();

            app.MapControllers();

            await app.RunAsync();
        }
    }
}