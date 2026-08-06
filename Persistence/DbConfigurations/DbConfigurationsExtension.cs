using Domain;
using Microsoft.EntityFrameworkCore;
using Persistence.DbConfigurations.Configurations;

namespace Persistence.DbConfigurations
{
    public static class DbConfigurationsExtension
    {
        public static ModelBuilder ApplyMyConfigurations(this ModelBuilder builder)
        {
            builder?.ApplyConfiguration<AppRefreshToken>(new AppRefreshTokenConfiguration());
            builder?.ApplyConfiguration<Appointment>(new AppointmentConfiguration());
            builder?.ApplyConfiguration<PhoneNumberCode>(new PhoneNumberCodeConfiguration());
            builder?.ApplyConfiguration<Calendar>(new CalendarConfiguration());
            builder?.ApplyConfiguration<AdminAccessLevel>(new AdminAccessLevelConfiguration());
            builder?.ApplyConfiguration<DefaultSchedule>(new DefaultScheduleConfiguration());
            builder?.ApplyConfiguration<Order>(new OrderConfiguration());
            builder?.ApplyConfiguration<OrderCreateConcurrencyHelper>(new OrderCreateConcurrencyHelperConfiguration());
            builder?.ApplyConfiguration<WorkTime>(new WorkTimeConfiguration());
           
            return builder;
        }
    }
}
