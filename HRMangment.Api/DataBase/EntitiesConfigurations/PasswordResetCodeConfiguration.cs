using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class PasswordResetCodeConfiguration : IEntityTypeConfiguration<PasswordResetCode>
    {
        public void Configure(EntityTypeBuilder<PasswordResetCode> builder)
        {
            builder.ToTable("PasswordResetCodes");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Email)
                   .HasMaxLength(256)
                   .IsRequired();

            builder.Property(x => x.CodeHash)
                   .HasMaxLength(256)
                   .IsRequired();

            builder.Property(x => x.Token)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.Property(x => x.ExpiresAt)
                   .IsRequired();

            builder.HasOne(x => x.AdminUser)
               .WithMany()
               .HasForeignKey(x => x.AdminUserId)
               .OnDelete(DeleteBehavior.Cascade);
        }
    }
}