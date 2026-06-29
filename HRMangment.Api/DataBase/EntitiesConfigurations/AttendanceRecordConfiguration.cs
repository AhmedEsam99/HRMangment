using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class AttendanceRecordConfiguration : IEntityTypeConfiguration<AttendanceRecord>
    {
        public void Configure(EntityTypeBuilder<AttendanceRecord> builder)
        {
            builder.ToTable("AttendanceRecords");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.Date)
                   .HasColumnType("date")
                   .IsRequired();

            builder.Property(a => a.CheckIn)
                   .HasColumnType("time");

            builder.Property(a => a.CheckOut)
                   .HasColumnType("time");

            builder.Property(a => a.Status)
                   .HasMaxLength(50)
                   .HasDefaultValue("Present");

            builder.Property(a => a.Notes)
                   .HasMaxLength(500);

            builder.HasOne(a => a.Employee)
                   .WithMany(e => e.AttendanceRecords)
                   .HasForeignKey(a => a.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}