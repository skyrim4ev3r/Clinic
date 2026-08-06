using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.DbConfigurations.Configurations
{
    public class PhoneNumberCodeConfiguration : IEntityTypeConfiguration<PhoneNumberCode>
    {
        public void Configure(EntityTypeBuilder<PhoneNumberCode> builder)
        {
            builder?.HasOne(x =>x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
