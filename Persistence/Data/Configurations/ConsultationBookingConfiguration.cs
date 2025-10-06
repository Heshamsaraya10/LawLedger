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
    public class ConsultationBookingConfiguration : IEntityTypeConfiguration<ConsultationBooking>
    {
        public void Configure(EntityTypeBuilder<ConsultationBooking> builder)
        {
            builder.ToTable("ConsultationBookings");
            builder.HasKey(cb => cb.Id);

            builder.HasOne(cb => cb.Client)
                   .WithMany(c => c.Bookings) 
                   .HasForeignKey(cb => cb.ClientId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(cb => cb.Lawyer)
                   .WithMany(l => l.Bookings) 
                   .HasForeignKey(cb => cb.LawyerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(cb => cb.ScheduledAt)
                 .IsRequired();

            builder.Property(cb => cb.DurationMinutes)
                   .IsRequired();

            builder.Property(cb => cb.Notes)
                   .HasMaxLength(1000);

            builder.Property(cb => cb.Status)
                   .HasConversion(
                        x => x.ToString(),
                        x => (BookingStatus)Enum.Parse(typeof(BookingStatus), x))
                   .IsRequired();

            builder.Property(cb => cb.IsDeleted)
                   .HasDefaultValue(false);
        }
    }
}
