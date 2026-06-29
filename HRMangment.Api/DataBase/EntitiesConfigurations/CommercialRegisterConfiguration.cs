using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class CommercialRegisterConfiguration : IEntityTypeConfiguration<CommercialRegister>
    {
        public void Configure(EntityTypeBuilder<CommercialRegister> builder)
        {
            builder.ToTable("CommercialRegisters");

            builder.HasKey(cr => cr.CompanyId);

            builder.Property(cr => cr.RegisterNumber)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(cr => cr.IssueDate)
                   .HasColumnType("date")
                   .IsRequired();

            builder.Property(cr => cr.ExpiryDate)
                   .HasColumnType("date")
                   .IsRequired();

            builder.Property(cr => cr.Status)
                   .HasMaxLength(50)
                   .HasDefaultValue("Active");

            builder.Property(cr => cr.FilePath)
                   .HasMaxLength(500);

            builder.Property(cr => cr.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(cr => cr.UpdatedAt)
                   .IsRequired(false);

            builder.HasOne(cr => cr.Company)
                   .WithMany(c => c.CommercialRegisters)
                   .HasForeignKey(cr => cr.CompanyId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}