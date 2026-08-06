using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.DbConfigurations.Configurations
{
    public class DefaultScheduleConfiguration : IEntityTypeConfiguration<DefaultSchedule>
    {
        public void Configure(EntityTypeBuilder<DefaultSchedule> builder)
        {
            builder?.HasOne(x => x.ClinikService)
                .WithMany()
                .HasForeignKey(x => x.ClinikServiceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
