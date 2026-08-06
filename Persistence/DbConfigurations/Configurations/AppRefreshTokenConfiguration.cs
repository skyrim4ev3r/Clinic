using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.DbConfigurations.Configurations
{
    public class AppRefreshTokenConfiguration : IEntityTypeConfiguration<AppRefreshToken>
    {
        public void Configure(EntityTypeBuilder<AppRefreshToken> builder)
        {
            builder?.HasOne(x =>x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
