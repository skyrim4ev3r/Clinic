using Microsoft.EntityFrameworkCore;
using Persistence;
using Quartz;

namespace API.Extensions.IServiceCollectionExtensions
{
    public static class PersistenceServiceExtension
    {
        public static IServiceCollection AddPersistenceServices(
            this IServiceCollection services,IConfiguration config)
        {
            services.AddDbContext<DataContext>(opt =>
            {
                //opt.UseSqlite(config.GetConnectionString("DefaultConnection"));
                opt.UseSqlServer(config.GetConnectionString("DbConnection"));
                //opt.UseSqlite(_config.GetSection("ConnectionStrings")["DefaultConnection"]);
            });
           
            return services;
        }
    }
}
