using Microsoft.EntityFrameworkCore;
using ToDoList.DAL.Persistence;
using ToDoList.DAL.Repositories.Base;
using ToDoList.DAL.Repositories.Realizations.Base;

namespace ToDoList.WebApi.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddRepositoryServices(this IServiceCollection services)
        {
            services.AddScoped<IRepositoryWrapper, RepositoryWrapper>();
        }

        public static void AddApplicationServices(this IServiceCollection services, ConfigurationManager configuration)
        {
            var connectionString = configuration.GetRequiredConnectionString();

            services.AddDbContext<ToDoListDbContext>(options =>
            {
                options.UseSqlServer(connectionString, opt =>
                {
                    opt.EnableRetryOnFailure();
                    opt.MigrationsAssembly(typeof(ToDoListDbContext).Assembly);
                    opt.MigrationsHistoryTable("_EFMigrationsHistory", schema: "entity_framework");
                });
            });
        }
    }
}