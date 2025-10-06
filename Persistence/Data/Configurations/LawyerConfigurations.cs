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
    public class LawyerConfigurations : IEntityTypeConfiguration<Lawyer>
    {
        public void Configure(EntityTypeBuilder<Lawyer> builder)
        {
            builder.ToTable("Lawyers");

            builder.HasKey(l => l.Id);

            builder.Property(l => l.NameArabic)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(l => l.NameEnglish)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(l => l.Email)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(l => l.PhoneNumber)
                .HasMaxLength(20);

            builder.Property(l => l.BarLicenseNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(l => l.JoinedDate)
                .IsRequired();

            builder.HasMany(l => l.Cases)
                .WithOne(c => c.Lawyer)
                .HasForeignKey(c => c.LawyerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(l => l.Ratings)
                  .WithOne(r => r.Lawyer)
                 .HasForeignKey(r => r.LawyerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
