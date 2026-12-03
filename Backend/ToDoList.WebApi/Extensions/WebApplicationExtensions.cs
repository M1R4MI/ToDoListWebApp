using Microsoft.EntityFrameworkCore;
using ToDoList.DAL.Persistence;

namespace ToDoList.WebApi.Extensions
{
    public static class WebApplicationExtensions
    {
        public static async Task ApplyMigrations(this WebApplication app)
        {
            var logger = app.Services.GetRequiredService<ILogger<Program>>();

            try
            {
                var todolistContext = app.Services.GetRequiredService<ToDoListDbContext>();
                await todolistContext.Database.MigrateAsync();
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "An error occured during startup migration");
            }
        }
    }
}