using Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Persistence.DbConfigurations;

namespace Persistence
{
    public class DataContext : IdentityDbContext
    <AppUser, AppRole, string, AppUserClaim, AppUserRole, AppUserLogin, AppRoleClaim,
        AppUserToken>
    {
        public virtual DbSet<AdminAccessLevel> AdminAccessLevels { get; set; }
        public virtual DbSet<Appointment> Appointments { get; set; }
        public virtual DbSet<AppRefreshToken> AppRefreshTokens { get; set; }
        public virtual DbSet<Calendar> Calendars { get; set; }
        public virtual DbSet<ClinikService> ClinikServices { get; set; }
        public virtual DbSet<DefaultSchedule> DefaultSchedules { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderCreateConcurrencyHelper> OrderCreateConcurrencyHelpers { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
        public virtual DbSet<ContactUs> ContactUsTb { get; set; }
        public virtual DbSet<PhoneNumberCode> PhoneNumberCodes { get; set; }
        public virtual DbSet<WorkTime> WorkTimes { get; set; }
        public virtual DbSet<CustomPayment> CustomPayments { get; set; }

        public DataContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyMyConfigurations();
        }
    }
}
