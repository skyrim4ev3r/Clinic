using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.DbConfigurations.Configurations
{
    public class AdminAccessLevelConfiguration : IEntityTypeConfiguration<AdminAccessLevel>
    {
        public void Configure(EntityTypeBuilder<AdminAccessLevel> builder)
        {
            builder?.HasKey(x => x.UserId);
            builder?.HasOne(x =>x.User)
                .WithOne()
                .HasForeignKey<AdminAccessLevel>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
