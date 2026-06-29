using HRMangment.Api.Data_Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class AdminUserConfiguration : IEntityTypeConfiguration<AdminUser>
    {
        public void Configure(EntityTypeBuilder<AdminUser> builder)
        {
            builder.ToTable("AdminUsers");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Username)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(a => a.Email)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.HasIndex(a => a.Email)
                   .IsUnique();

            builder.Property(a => a.PasswordHash)
                   .IsRequired();

            builder.Property(a => a.PasswordSalt)
                   .IsRequired();
        }
    }
}