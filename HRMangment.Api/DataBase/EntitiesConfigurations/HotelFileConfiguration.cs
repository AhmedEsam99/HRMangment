using HRMangment.Api.Entities;
using HRMangment.Api.Data_Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class HotelFileConfiguration : IEntityTypeConfiguration<HotelFile>
    {
        public void Configure(EntityTypeBuilder<HotelFile> builder)
        {
            builder.ToTable("HotelFiles");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.FileName)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(x => x.FilePath)
                   .HasMaxLength(500)
                   .IsRequired();

            builder.Property(x => x.OriginalFileName)
                   .HasMaxLength(255);

            builder.Property(x => x.ContentType)
                   .HasMaxLength(150);

            builder.Property(x => x.SizeBytes)
                   .IsRequired();

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.HasIndex(x => x.CreatedAt);
        }
    }
}