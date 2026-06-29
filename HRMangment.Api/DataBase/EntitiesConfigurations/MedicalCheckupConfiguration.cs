using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class MedicalCheckupConfiguration : IEntityTypeConfiguration<MedicalCheckup>
    {
        public void Configure(EntityTypeBuilder<MedicalCheckup> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.EmployeeName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Department)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Status)
                .HasConversion<string>()   // يخزن Enum كـ string
                .IsRequired();
        }
    }
}

