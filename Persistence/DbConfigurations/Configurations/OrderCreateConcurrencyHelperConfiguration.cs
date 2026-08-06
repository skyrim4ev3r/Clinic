using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.DbConfigurations.Configurations
{
    public class OrderCreateConcurrencyHelperConfiguration : IEntityTypeConfiguration<OrderCreateConcurrencyHelper>
    {
        public void Configure(EntityTypeBuilder<OrderCreateConcurrencyHelper> builder)
        {
            builder?.HasOne(x => x.User)
                .WithOne()
                .HasForeignKey<OrderCreateConcurrencyHelper>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder?.Property(x => x.UpdatedAt)
                .IsConcurrencyToken();

            builder?.HasKey(x => x.UserId);
        }
    }
}
