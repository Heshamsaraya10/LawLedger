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
    public class DocumentConfigurations : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.ToTable("Documents");
            builder.HasKey(d => d.Id);

            builder.Property(d => d.FileNameAr)
              .IsRequired()
              .HasMaxLength(255);

            builder.Property(d => d.FileNameEn)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.Property(d => d.FilePath)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(d => d.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(d => d.FileSize)
                .IsRequired();

            builder.Property(d => d.UploadedAt)
                .IsRequired();

            builder.HasOne(d => d.Case)
                   .WithMany(c => c.Documents)
                   .HasForeignKey(d => d.CaseId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(d => d.CaseId);
            builder.HasIndex(d => d.UploadedByUserId);

        }
    }
}
