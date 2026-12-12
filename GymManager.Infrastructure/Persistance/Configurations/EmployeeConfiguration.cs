using GymManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManager.Infrastructure.Persistance.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees");

            builder.Property(x => x.WebsiteUrl)
                .IsRequired()
                .HasMaxLength(200)
                .IsUnicode(false);


            builder.Property(x => x.ImageUrl)
                .IsRequired()
                .HasMaxLength(400);

            builder.Property(x => x.UserId)
                .IsRequired();
        }

    }


}
