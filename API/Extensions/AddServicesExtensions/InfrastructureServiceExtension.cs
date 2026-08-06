using API.Services.CaptchaService.Services;
using Application.Interfaces.IAccessors;
using Application.Interfaces.IAppRandomHelpers;
using Application.Interfaces.ICaptchaServices;
using Application.Interfaces.ISmsServices;
using Application.Interfaces.ITokenServices;
using Application.Interfaces.IVerifyPhoneNumberServices;
using Application.Interfaces.IZarinPalServices;
using AspNetCoreRateLimit;
using Infrastructure.Accessors;
using Infrastructure.AppRandomHelpers;
using Infrastructure.QuartzServices;
using Infrastructure.SmsServices;
using Infrastructure.TokenServices;
using Infrastructure.VerifyPhoneNumberServices;
using Infrastructure.ZarinPalServices;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Quartz;

namespace API.Extensions.IServiceCollectionExtensions
{
    public static class InfrastructureServiceExtension
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,IConfiguration config)
        {
            services.AddScoped<IUserAccessor, UserAccessor>();
            services.AddScoped<IAppRandomHelper, AppRandomHelper>();
            //services.AddTransient<ICaptchaService, CaptchaService>();
            services.AddQuartz(q =>
            {
                q.UseMicrosoftDependencyInjectionScopedJobFactory();

                var jobKey = new JobKey("AppJob");

                q.AddJob<AutoDeleteExpiredAppointment>(opts => opts.WithIdentity(jobKey));

                q.AddTrigger(opts => opts
                    .ForJob(jobKey)
                    .WithIdentity("AppJob-trigger")
                    //.WithCronSchedule("10 1,8,16,23,31,38,46,53 0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20,21,22,23 ? * * *"));
                    .WithSimpleSchedule(x => x.WithIntervalInMinutes(30).RepeatForever()));
            });

            services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

            services.AddSingleton(x => config.GetSection("Jwt").Get<TokenServiceSettings>());
            services.AddScoped<ITokenService, TokenService>();

            services.AddSingleton<ISmsSettings, SmsSettings>(s => config.GetSection("Sms").Get<SmsSettings>());
            services.AddTransient<ISmsService, SmsService>();
            services.AddTransient<ICaptchaService, CaptchaService>();
            services.AddTransient<IPhoneNumberService, PhoneNumberService>();
            services.AddTransient<IZarinPalService, ZarinPalService>();

            return services;
        }
    }
}
