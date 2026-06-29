using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.ToTable("Companies");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(c => c.Code)
                   .HasMaxLength(50);

            builder.Property(c => c.CommercialRegisterNumber)
                   .HasMaxLength(100);

            builder.Property(c => c.TaxNumber)
                   .HasMaxLength(100);

            builder.Property(c => c.IsActive)
                   .HasDefaultValue(true);

            builder.HasIndex(c => c.Name)
                   .IsUnique();
        }
    }
}