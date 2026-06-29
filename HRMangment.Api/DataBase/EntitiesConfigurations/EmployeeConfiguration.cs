using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees");

            // PK
            builder.HasKey(e => e.Id);

            #region Basic Info

            builder.Property(e => e.Name)
                   .HasMaxLength(200)
                   .IsRequired();

            // FileNo is int? => no MaxLength
            builder.Property(e => e.FileNo)
                   .IsRequired(false);

            builder.HasIndex(e => e.FileNo)
                   .IsUnique();

            builder.Property(e => e.Status)
                   .HasMaxLength(50)
                   .HasDefaultValue("Active");

            builder.Property(e => e.Notes)
                   .HasMaxLength(1000);

            builder.Property(e => e.BackFromVacationDate)
                   .HasColumnType("date");

            #endregion Basic Info

            #region Contact / Personal

            builder.Property(e => e.Email)
                   .HasMaxLength(200);

            builder.Property(e => e.PhoneNumber)
                   .HasMaxLength(50);

            builder.Property(e => e.ProfileImagePath)
                   .HasMaxLength(500);

            #endregion Contact / Personal

            #region Department / Position / Company (text mapping from sheet)

            builder.Property(e => e.DepartmentName)
                   .HasMaxLength(200);

            builder.Property(e => e.PositionName)
                   .HasMaxLength(200);

            builder.Property(e => e.CompanyName)
                   .HasMaxLength(200);

            builder.Property(e => e.ResidencyCompanyName)
                   .HasMaxLength(200);

            #endregion Department / Position / Company (text mapping from sheet)

            #region Employment Info

            builder.Property(e => e.HiringDate)
                   .HasColumnType("date");

            builder.Property(e => e.BasicSalary)
                   .HasColumnType("decimal(18,2)");

            #endregion Employment Info

            #region Passport / Residency / Medical (Columns in Employee)

            builder.Property(e => e.Nationality)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(e => e.CivilNumber)
                   .HasMaxLength(50);

            builder.Property(e => e.DateOfBirth)
                   .HasColumnType("date");

            builder.Property(e => e.PassportNumber)
                   .HasMaxLength(50);

            builder.Property(e => e.PassportExpiryDate)
                   .HasColumnType("date");

            builder.Property(e => e.ResidencyNumber)
                   .HasMaxLength(50);

            builder.Property(e => e.ResidencyExpiryDate)
                   .HasColumnType("date");

            builder.Property(e => e.MedicalReportNumber)
                   .HasMaxLength(50);

            builder.Property(e => e.MedicalReportExpiry)
                   .HasColumnType("date");

            builder.Property(e => e.PassportInOutStatus)
                   .HasMaxLength(100);

            #endregion Passport / Residency / Medical (Columns in Employee)

            #region Relations

            builder.HasOne(e => e.Company)
                   .WithMany(c => c.Employees)
                   .HasForeignKey(e => e.CompanyId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Department)
                   .WithMany(d => d.Employees)
                   .HasForeignKey(e => e.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Position)
                   .WithMany(p => p.Employees)
                   .HasForeignKey(e => e.PositionId)
                   .OnDelete(DeleteBehavior.Restrict);

            // ✅ EmployeeDocuments (ملفات/صور)
            builder.HasMany(e => e.EmployeeDocuments)
                   .WithOne(d => d.Employee)
                   .HasForeignKey(d => d.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            #endregion Relations
        }
    }
}