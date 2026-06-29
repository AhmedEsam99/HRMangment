using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRMangment.Api.DataBase.EntitiesConfigurations
{
    public class LeaveRequestConfiguration : IEntityTypeConfiguration<LeaveRequest>
    {
        public void Configure(EntityTypeBuilder<LeaveRequest> builder)
        {
            builder.ToTable("LeaveRequests");

            builder.HasKey(l => l.Id);

            builder.Property(l => l.EmployeeId)
                   .IsRequired();

            builder.Property(l => l.LeaveType)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(l => l.FromDate)
                   .HasColumnType("date")
                   .IsRequired();

            builder.Property(l => l.ToDate)
                   .HasColumnType("date")
                   .IsRequired();

            builder.Property(l => l.Status)
                   .HasMaxLength(50)
                   .IsRequired()
                   .HasDefaultValue("Pending");

            builder.Property(l => l.Reason)
                   .HasMaxLength(1000)
                   .IsRequired(false);

            builder.Property(l => l.DecisionNotes)
                   .HasMaxLength(1000)
                   .IsRequired(false);

            builder.Property(l => l.CreatedAt)
                   .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(l => l.Employee)
                   .WithMany(e => e.LeaveRequests)
                   .HasForeignKey(l => l.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ✅ Constraint: ToDate لازم تكون >= FromDate
            builder.HasCheckConstraint("CK_LeaveRequests_DateRange", "[ToDate] >= [FromDate]");
        }
    }
}