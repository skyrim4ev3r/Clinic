using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.DbConfigurations.Configurations
{
    public class WorkTimeConfiguration : IEntityTypeConfiguration<WorkTime>
    {
        public void Configure(EntityTypeBuilder<WorkTime> builder)
        {
            builder?.HasOne(x =>x.ClinikService)
                .WithMany(x => x.WorkTimes)
                .HasForeignKey(x => x.ClinikServiceId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder?.HasOne(x =>x.Calendar)
                .WithMany(x => x.WorkTimes)
                .HasForeignKey(x => new { x.Year, x.Month, x.Day })
                .OnDelete(DeleteBehavior.Restrict);
            builder?.Property(x => x.UpdatedAt)
                .IsConcurrencyToken();
        }
    }
}
