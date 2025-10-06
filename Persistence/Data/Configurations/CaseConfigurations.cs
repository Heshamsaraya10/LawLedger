using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Configurations
{
    public class CaseConfigurations : IEntityTypeConfiguration<Case>
    {
        public void Configure(EntityTypeBuilder<Case> builder)
        {
            builder.ToTable("Cases");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(c => c.Description)
            .HasMaxLength(2000);

            builder.Property(c => c.Status)
            .HasConversion(
                     x => x.ToString(),
                     x => (CaseStatus)Enum.Parse(typeof(CaseStatus), x)).IsRequired();

            builder.Property(c => c.OpenedDate)
                   .IsRequired();

            builder.Property(c => c.ClosedDate)
                   .IsRequired(false);

            builder.HasOne(c => c.Client)
                   .WithMany(cl => cl.Cases)
                   .HasForeignKey(c => c.ClientId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Lawyer)
                 .WithMany(l => l.Cases)
                 .HasForeignKey(c => c.LawyerId)
                 .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Documents)
                   .WithOne(d => d.Case)
                   .HasForeignKey(d => d.CaseId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Hearings)
              .WithOne(h => h.Case)
              .HasForeignKey(h => h.CaseId)
              .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(c => c.Court)
              .WithMany(court => court.Cases)
              .HasForeignKey(c => c.CourtId)
              .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
