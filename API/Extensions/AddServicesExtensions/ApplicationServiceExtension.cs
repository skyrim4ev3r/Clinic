using Application.Interfaces.IAccessors;
using Application.Interfaces.IAppRandomHelpers;
using AspNetCoreRateLimit;
using Infrastructure.Accessors;
using Infrastructure.AppRandomHelpers;
using Infrastructure.QuartzServices;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Quartz;

namespace API.Extensions.IServiceCollectionExtensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,IConfiguration config)
        {
            services.AddMediatR(typeof(Application.Core.AppException).Assembly);
            services.AddAutoMapper(typeof(Application.Core.AppException).Assembly);
           
            return services;
        }
    }
}
