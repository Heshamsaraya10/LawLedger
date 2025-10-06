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
    public class HearingConfigurations : IEntityTypeConfiguration<Hearing>
    {
        public void Configure(EntityTypeBuilder<Hearing> builder)
        {
            builder.ToTable("Hearings");

            builder.HasKey(h => h.Id);

            builder.Property(h => h.HearingDate)
                   .IsRequired();

            builder.Property(h => h.Outcome)
                   .HasMaxLength(500);

            builder.Property(h => h.JudgeNameAr)
                   .HasMaxLength(200);

            builder.Property(h => h.JudgeNameEn)
                   .HasMaxLength(200);

            builder.Property(c => c.IsDeleted)
                   .HasDefaultValue(false);


            builder.HasOne(h => h.Case)
                   .WithMany(c => c.Hearings)
                   .HasForeignKey(h => h.CaseId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(h => h.Court)
                   .WithMany(c => c.Hearings)
                   .HasForeignKey(h => h.CourtId)
                   .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
