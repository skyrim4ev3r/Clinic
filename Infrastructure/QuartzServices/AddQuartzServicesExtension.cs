using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Quartz.Impl;

namespace Infrastructure.QuartzServices
{
    public static class AddQuartzServicesExtension
    {
        public static IServiceCollection AddQuartzServices(this IServiceCollection services)
        {

            services.AddQuartz(q =>
            {
                ISchedulerFactory schedFact = new StdSchedulerFactory();

                // get a scheduler, start the schedular before triggers or anything else
                IScheduler sched = schedFact.GetScheduler().Result;
                sched.Start();

                //q.UseMicrosoftDependencyInjectionScopedJobFactory();

                //var jobKey = new JobKey("AppJob");

                //q.AddJob<AutoSmsForAppointment>(opts => opts.WithIdentity(jobKey)).build;

                //q.AddTrigger(opts => opts
                //    .ForJob(jobKey)
                //    .WithIdentity("AppJob-trigger")
                //    .WithCronSchedule("0,5,10,15,20,25,30,35,40,45,50,55 0 0 ? * * *"))
                //;

                IJobDetail job = JobBuilder.Create<AutoDeleteExpiredAppointment>()
                            .WithIdentity("job1", "group1")
                            .Build();

                // create trigger
                ITrigger trigger = TriggerBuilder.Create()
                    .WithIdentity("trigger1", "group1")
                    .WithSimpleSchedule(x => x.WithIntervalInMinutes(30).RepeatForever())
                    .Build();

                // Schedule the job using the job and trigger 
                sched.ScheduleJob(job, trigger);

                //trigger.StartTimeUtc = Quartz.TriggerUtils.GetEvenSecondDate(DateTime.UtcNow);
            });
            services.AddQuartzHostedService(
                q =>
                {
                    q.WaitForJobsToComplete = true;
                    q.AwaitApplicationStarted = true;
                });

            return services;

            //}

            //public static async Task<IServiceCollection> AddQuartzServices(this IServiceCollection services)
            //{
            //    StdSchedulerFactory factory = new StdSchedulerFactory();

            //    // get a scheduler
            //    IScheduler scheduler = await factory.GetScheduler();
            //    await scheduler.Start();

            //    // define the job and tie it to our HelloJob class
            //    IJobDetail job = JobBuilder.Create<AutoSmsForAppointment>()
            //        .WithIdentity("myJob", "group1")
            //        .Build();

            //    // Trigger the job to run now, and then every 4 seconds
            //    ITrigger trigger = TriggerBuilder.Create()
            //        .WithIdentity("myTrigger", "group1")
            //        .StartNow()
            //        .WithSimpleSchedule(x => x
            //            .WithIntervalInSeconds(4)
            //            .RepeatForever())
            //    .Build();

            //    await scheduler.ScheduleJob(job, trigger);
            //    return services;
            //}

            //    public static async Task<IServiceCollection> AddQuartzServices(this IServiceCollection services)
            //    {
            //        var sched = await SchedulerBuilder.Create()
            //// default max concurrency is 10
            //.UseDefaultThreadPool(x => x.MaxConcurrency = 5)
            //// this is the default 
            //// .WithMisfireThreshold(TimeSpan.FromSeconds(60))
            //.UsePersistentStore(x =>
            //{
            //    // force job data map values to be considered as strings
            //    // prevents nasty surprises if object is accidentally serialized and then 
            //    // serialization format breaks, defaults to false
            //    x.UseProperties = true;
            //    x.UseClustering();
            //    x.UseSqlServer("my connection string");
            //    // this requires Quartz.Serialization.Json NuGet package
            //    x.UseJsonSerializer();
            //})
            //// job initialization plugin handles our xml reading, without it defaults are used
            //// requires Quartz.Plugins NuGet package
            //.UseXmlSchedulingConfiguration(x =>
            //{
            //    x.Files = new[] { "~/quartz_jobs.xml" };
            //    // this is the default
            //    x.FailOnFileNotFound = true;
            //    // this is not the default
            //    x.FailOnSchedulingError = true;
            //})
            //.BuildScheduler();

            //        await scheduler.Start();

            //        return services;
            //    }
            //}
        }
    }
}
