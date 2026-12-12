using GymManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManager.Infrastructure.Persistance.Configurations
{
    public class EmployeeEventConfiguration : IEntityTypeConfiguration<EmployeeEvent>
    {
        public void Configure(EntityTypeBuilder<EmployeeEvent> builder)
        {
            builder.ToTable("EmployeeEvents");

            builder.Property(x => x.UserId)
                .IsRequired();

            builder
                .HasOne(x => x.user)
                .WithMany(x => x.EmployeeEvent)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
