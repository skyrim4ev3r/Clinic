using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.DbConfigurations.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder?.HasOne(x => x.User)
                .WithMany(x => x.Appointments)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            
            builder?.HasOne(x => x.WorkTime)
                .WithMany(x => x.Appointments)
                .HasForeignKey(x => x.WorkTimeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder?.HasOne(x => x.Order)
                .WithMany(x => x.Appointments)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder?.Property(x => x.UpdatedAt)
                .IsConcurrencyToken();

            builder?.HasMany(x => x.CustomPayments)
                .WithOne(x => x.Appointment)
                .HasForeignKey(x => x.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
