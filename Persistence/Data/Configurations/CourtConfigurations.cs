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
    public class CourtConfigurations : IEntityTypeConfiguration<Court>
    {
        public void Configure(EntityTypeBuilder<Court> builder)
        {
            builder.ToTable("Courts");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.NameArabic)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(c => c.NameEnglish)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(c => c.Location)
                   .HasMaxLength(300);

            builder.Property(c => c.IsDeleted)
                   .HasDefaultValue(false);

            builder.HasMany(c => c.Hearings)
                   .WithOne(h => h.Court) 
                   .HasForeignKey(h => h.CourtId) 
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
