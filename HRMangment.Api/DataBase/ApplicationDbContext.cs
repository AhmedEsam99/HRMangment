using System.Reflection;
using HRMangment.Api.Entities;
using HRMangment.Api.Data_Base;
using Microsoft.EntityFrameworkCore;

namespace HRMangment.Api.DataBase
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<ExpiringDocument> ExpiringDocuments { get; set; }
        public DbSet<AttendanceRecord> AttendanceRecords { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<PayrollRecord> PayrollRecords { get; set; }
        public DbSet<CommercialRegister> CommercialRegisters { get; set; }
        public DbSet<TaxRecord> TaxRecords { get; set; }
        public DbSet<PasswordResetCode> PasswordResetCodes { get; set; } = default!;
        public DbSet<AppJobState> AppJobStates { get; set; }
        public DbSet<EmployeeDocument> EmployeeDocuments { get; set; }
        public DbSet<HotelFile> HotelFiles { get; set; }
        public DbSet<TaxProfile> TaxProfiles { get; set; }
        public DbSet<Certificate> Certificates { get; set; }
        public DbSet<CertificateFile> CertificateFiles { get; set; }
        public DbSet<TaxProfileFile> TaxProfileFiles { get; set; }
        public DbSet<EmployeeWarning> EmployeeWarnings { get; set; }
        public DbSet<EmployeeContract> EmployeeContracts { get; set; }
        public DbSet<CashFund> CashFunds { get; set; }
        public DbSet<CashFundTransaction> CashFundTransactions { get; set; }
        public DbSet<EmployeeDue> EmployeeDues { get; set; }
        public DbSet<EmployeeWalletTransaction> EmployeeWalletTransactions { get; set; }
        public DbSet<MedicalCheckup> MedicalCheckups { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmployeeDocument>()
    .Property(x => x.FileType)
    .HasConversion<string>();
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}