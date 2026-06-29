using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class EmployeeContractConfiguration : IEntityTypeConfiguration<EmployeeContract>
    {
        public void Configure(EntityTypeBuilder<EmployeeContract> builder)
        {
            builder.ToTable("EmployeeContracts");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.StartDate).HasColumnType("date").IsRequired();
            builder.Property(x => x.EndDate).HasColumnType("date").IsRequired();

            builder.Property(x => x.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            // ✅ علاقة الموظف - FK واحد فقط
            builder.HasOne(x => x.Employee)
                   .WithMany(e => e.EmployeeContracts)
                   .HasForeignKey(x => x.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ✅ علاقة ملف العقد
            builder.HasOne(x => x.EmployeeDocument)
                   .WithMany()
                   .HasForeignKey(x => x.EmployeeDocumentId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasCheckConstraint("CK_EmployeeContracts_DateRange", "[EndDate] >= [StartDate]");
        }
    }
}