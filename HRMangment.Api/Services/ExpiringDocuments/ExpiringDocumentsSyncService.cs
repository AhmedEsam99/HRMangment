using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Services.ExpiringDocuments
{
    public class ExpiringDocumentsSyncService : IExpiringDocumentsSyncService
    {
        private readonly ApplicationDbContext _context;

        public ExpiringDocumentsSyncService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SyncAsync(CancellationToken ct = default)
        {
            var employees = await _context.Employees
                .AsNoTracking()
                .Select(e => new
                {
                    e.Id,
                    e.CompanyId,

                    e.PassportNumber,
                    e.PassportExpiryDate,

                    e.ResidencyNumber,
                    e.ResidencyExpiryDate,

                    e.MedicalReportNumber,
                    e.MedicalReportExpiry
                })
                .ToListAsync(ct);

            foreach (var e in employees)
            {
                // Passport
                if (e.PassportExpiryDate.HasValue)
                {
                    await UpsertAsync(
                        employeeId: e.Id,
                        companyId: e.CompanyId,
                        docType: "Passport",
                        docNumber: e.PassportNumber,
                        expiryDate: e.PassportExpiryDate.Value,
                        ct: ct);
                }

                // Residency
                if (e.ResidencyExpiryDate.HasValue)
                {
                    await UpsertAsync(
                        employeeId: e.Id,
                        companyId: e.CompanyId,
                        docType: "Residency",
                        docNumber: e.ResidencyNumber,
                        expiryDate: e.ResidencyExpiryDate.Value,
                        ct: ct);
                }

                // Medical Report
                if (e.MedicalReportExpiry.HasValue)
                {
                    await UpsertAsync(
                        employeeId: e.Id,
                        companyId: e.CompanyId,
                        docType: "MedicalReport",
                        docNumber: e.MedicalReportNumber,
                        expiryDate: e.MedicalReportExpiry.Value,
                        ct: ct);
                }
            }

            await _context.SaveChangesAsync(ct);
        }

        private async Task UpsertAsync(
            Guid employeeId,
            Guid? companyId,
            string docType,
            string? docNumber,
            DateTime expiryDate,
            CancellationToken ct)
        {
            var existing = await _context.ExpiringDocuments
                .FirstOrDefaultAsync(d => d.EmployeeId == employeeId && d.DocumentType == docType, ct);

            var expiryUtc = DateTime.SpecifyKind(expiryDate, DateTimeKind.Utc);

            var newStatus = CalcStatus(expiryUtc);
            var newPriority = CalcPriority(expiryUtc);

            if (existing is null)
            {
                _context.ExpiringDocuments.Add(new ExpiringDocument
                {
                    Id = Guid.NewGuid(),
                    EmployeeId = employeeId,
                    CompanyId = companyId,
                    DocumentType = docType,
                    DocumentNumber = docNumber,
                    ExpiryDate = expiryUtc,
                    Status = newStatus,
                    Priority = newPriority
                });
            }
            else
            {
                if (existing.CompanyId != companyId ||
                    existing.DocumentNumber != docNumber ||
                    existing.ExpiryDate != expiryUtc ||
                    existing.Status != newStatus ||
                    existing.Priority != newPriority)
                {
                    existing.CompanyId = companyId;
                    existing.DocumentNumber = docNumber;
                    existing.ExpiryDate = expiryUtc;
                    existing.Status = newStatus;
                    existing.Priority = newPriority;
                }
            }
        }

        private static DocumentPriority CalcPriority(DateTime expiryDateUtc)
        {
            var days = (expiryDateUtc.Date - DateTime.UtcNow.Date).TotalDays;
            if (days <= 7) return DocumentPriority.Urgent;
            if (days <= 30) return DocumentPriority.Low;
            return DocumentPriority.Normal;
        }

        private static DocumentStatus CalcStatus(DateTime expiryDateUtc)
        {
            return expiryDateUtc.Date < DateTime.UtcNow.Date
                ? DocumentStatus.Expired
                : DocumentStatus.Valid;
        }
    }
}