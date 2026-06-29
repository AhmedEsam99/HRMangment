using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using HRMangment.Api.Pagnation;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Contract.Common;
using HRMangment.Api.Contract.EmployeeWalletTransaction;

namespace HRMangment.Api.Services.EmployeeWallet
{
    public class EmployeeWalletService : IEmployeeWalletService
    {
        private readonly ApplicationDbContext _context;

        public EmployeeWalletService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<object>> ListAllAsync(ListAllMoneyRequest request, CancellationToken ct = default)
        {
            if (request.PageNumber < 1) request.PageNumber = 1;
            if (request.PageSize < 1) request.PageSize = 20;

            var q = _context.EmployeeWalletTransactions
                .AsNoTracking()
                .Include(x => x.Employee).ThenInclude(e => e.Department)
                .Include(x => x.Employee).ThenInclude(e => e.Position)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Type))
            {
                var t = request.Type.Trim();
                q = q.Where(x => x.Type == t);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var s = request.Search.Trim();
                q = q.Where(x =>
                    x.Employee!.Name.Contains(s) ||
                    (x.Employee!.CivilNumber != null && x.Employee!.CivilNumber.Contains(s)));
            }

            var total = await q.CountAsync(ct);

            var rows = await q
                .OrderByDescending(x => x.CreatedAtUtc)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new
                {
                    x.Id,
                    x.Type,
                    x.Amount,
                    x.BalanceAfter,
                    x.Reason,
                    x.ReferenceType,
                    x.ReferenceId,
                    x.CreatedAtUtc,
                    Employee = new
                    {
                        x.Employee!.Id,
                        x.Employee.Name,
                        x.Employee.FileNo,
                        DepartmentName = x.Employee.Department != null ? x.Employee.Department.Name : x.Employee.DepartmentName,
                        PositionName = x.Employee.Position != null ? x.Employee.Position.Name : x.Employee.PositionName,
                        x.Employee.ProfileImagePath
                    }
                })
                .ToListAsync(ct);

            return new PagedResult<object>
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = total,
                Data = rows
            };
        }

        public Task<WalletTransactionResponse> OpeningBalanceAsync(WalletChangeRequest request, CancellationToken ct = default)
            => AddTxAsync(request, "Credit", "Opening Balance", ct);

        public Task<WalletTransactionResponse> CreditAsync(WalletChangeRequest request, CancellationToken ct = default)
            => AddTxAsync(request, "Credit", null, ct);

        public Task<WalletTransactionResponse> DebitAsync(WalletChangeRequest request, CancellationToken ct = default)
            => AddTxAsync(request, "Debit", null, ct);

        public async Task<WalletSummaryResponse> GetSummaryAsync(EmployeeSummaryRequest request, CancellationToken ct = default)
        {
            var exists = await _context.Employees.AnyAsync(e => e.Id == request.EmployeeId, ct);
            if (!exists) throw new KeyNotFoundException("Employee not found");

            var last = await _context.EmployeeWalletTransactions
                .AsNoTracking()
                .Where(x => x.EmployeeId == request.EmployeeId)
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(x => (decimal?)x.BalanceAfter)
                .FirstOrDefaultAsync(ct);

            return new WalletSummaryResponse
            {
                EmployeeId = request.EmployeeId,
                CurrentBalance = last ?? 0m
            };
        }

        public async Task<PagedResult<WalletTransactionResponse>> StatementAsync(PagedEmployeeStatementRequest request, CancellationToken ct = default)
        {
            if (request.PageNumber < 1) request.PageNumber = 1;
            if (request.PageSize < 1) request.PageSize = 20;

            var exists = await _context.Employees.AnyAsync(e => e.Id == request.EmployeeId, ct);
            if (!exists) throw new KeyNotFoundException("Employee not found");

            var q = _context.EmployeeWalletTransactions
                .AsNoTracking()
                .Where(x => x.EmployeeId == request.EmployeeId)
                .AsQueryable();

            if (request.FromDate.HasValue)
                q = q.Where(x => x.CreatedAtUtc >= request.FromDate.Value);

            if (request.ToDate.HasValue)
                q = q.Where(x => x.CreatedAtUtc <= request.ToDate.Value);

            var total = await q.CountAsync(ct);

            var rows = await q
                .OrderByDescending(x => x.CreatedAtUtc)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new WalletTransactionResponse
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    Type = x.Type,
                    Amount = x.Amount,
                    BalanceAfter = x.BalanceAfter,
                    Reason = x.Reason,
                    ReferenceType = x.ReferenceType,
                    ReferenceId = x.ReferenceId,
                    CreatedAtUtc = x.CreatedAtUtc
                })
                .ToListAsync(ct);

            return new PagedResult<WalletTransactionResponse>
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalCount = total,
                Data = rows
            };
        }

        private async Task<WalletTransactionResponse> AddTxAsync(WalletChangeRequest request, string type, string? defaultReason, CancellationToken ct)
        {
            if (request.Amount <= 0) throw new ArgumentException("Amount must be > 0");

            var exists = await _context.Employees.AnyAsync(e => e.Id == request.EmployeeId, ct);
            if (!exists) throw new KeyNotFoundException("Employee not found");

            // ✅ Transaction عشان الرصيد يبقى مضبوط
            await using var trx = await _context.Database.BeginTransactionAsync(ct);

            var lastBalance = await _context.EmployeeWalletTransactions
                .Where(x => x.EmployeeId == request.EmployeeId)
                .OrderByDescending(x => x.CreatedAtUtc)
                .Select(x => (decimal?)x.BalanceAfter)
                .FirstOrDefaultAsync(ct) ?? 0m;

            var newBalance = type == "Credit"
                ? lastBalance + request.Amount
                : lastBalance - request.Amount;

            // لو مش عايز سالب: if (newBalance < 0) throw new
            // InvalidOperationException("Insufficient balance");

            var entity = new EmployeeWalletTransaction
            {
                Id = Guid.NewGuid(),
                EmployeeId = request.EmployeeId,
                Type = type,
                Amount = request.Amount,
                BalanceAfter = newBalance,
                Reason = string.IsNullOrWhiteSpace(request.Reason) ? defaultReason : request.Reason.Trim(),
                ReferenceType = string.IsNullOrWhiteSpace(request.ReferenceType) ? null : request.ReferenceType.Trim(),
                ReferenceId = string.IsNullOrWhiteSpace(request.ReferenceId) ? null : request.ReferenceId.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.EmployeeWalletTransactions.Add(entity);
            await _context.SaveChangesAsync(ct);
            await trx.CommitAsync(ct);

            return new WalletTransactionResponse
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                Type = entity.Type,
                Amount = entity.Amount,
                BalanceAfter = entity.BalanceAfter,
                Reason = entity.Reason,
                ReferenceType = entity.ReferenceType,
                ReferenceId = entity.ReferenceId,
                CreatedAtUtc = entity.CreatedAtUtc
            };
        }
    }
}