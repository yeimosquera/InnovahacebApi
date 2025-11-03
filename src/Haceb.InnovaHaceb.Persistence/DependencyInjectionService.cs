using Haceb.InnovaHaceb.Application.Database;
using Haceb.InnovaHaceb.Persistence.DataBase;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace Haceb.InnovaHaceb.Persistence
{
    public static class DependencyInjectionService
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services,
            IConfiguration configuration)
        {

            services.AddDbContext<DataBaseSevice>(options =>
            options.UseSqlServer(configuration["SQLConnectionStrings"]));

            services.AddScoped<IDataBaseSevice, DataBaseSevice>();
            return services;
        }
    }
}
