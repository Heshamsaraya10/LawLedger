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
    public class ClientConfigurations : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.ToTable("Clients");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.NameArabic)
                 .IsRequired()
                 .HasMaxLength(100);

            builder.Property(c => c.NameEnglish)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Email)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(c => c.PhoneNumber)
                   .HasMaxLength(20);

            builder.Property(c => c.Address)
                   .HasMaxLength(300);

            builder.Property(c => c.Notes)
                   .HasMaxLength(2000);

            builder.Property(c => c.IsDeleted)
                    .HasDefaultValue(false);

            builder.HasMany(c => c.Cases)
                             .WithOne(cs => cs.Client)
                             .HasForeignKey(cs => cs.ClientId)
                             .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
