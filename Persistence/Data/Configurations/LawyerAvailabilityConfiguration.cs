using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Configurations
{
    public class LawyerAvailabilityConfiguration : IEntityTypeConfiguration<LawyerAvailability>
    {
        public void Configure(EntityTypeBuilder<LawyerAvailability> builder)
        {
            builder.ToTable("LawyerAvailabilities");
            builder.HasKey(la => la.Id);

            builder.HasOne(la => la.Lawyer)
                   .WithMany(l => l.Availabilities) 
                   .HasForeignKey(la => la.LawyerId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(la => la.DayOfWeek)
                   .IsRequired();

            builder.Property(la => la.StartTime)
                   .IsRequired();

            builder.Property(la => la.EndTime)
                   .IsRequired();

            builder.Property(la => la.IsDeleted)
                   .HasDefaultValue(false);
        }
    }
}
