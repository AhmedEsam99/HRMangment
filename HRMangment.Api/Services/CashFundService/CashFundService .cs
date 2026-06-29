using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using HRMangment.Api.Pagnation;
using Microsoft.EntityFrameworkCore;
using HRMangment.Api.Contract.CashFund;

namespace HRMangment.Api.Services.CashFundService
{
    public class CashFundService : ICashFundService
    {
        private readonly ApplicationDbContext _context;

        public CashFundService(ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<CashFund> GetOrCreateFundAsync(CancellationToken ct)
        {
            var fund = await _context.CashFunds.FirstOrDefaultAsync(ct);
            if (fund != null) return fund;

            fund = new CashFund
            {
                Id = Guid.NewGuid(),
                CurrentBalance = 0m,
                TotalIn = 0m,
                TotalOut = 0m,
                UpdatedAtUtc = DateTime.UtcNow
            };

            _context.CashFunds.Add(fund);
            await _context.SaveChangesAsync(ct);
            return fund;
        }

        public async Task<CashFundDashboardResponse> GetDashboardAsync(CancellationToken ct = default)
        {
            var fund = await GetOrCreateFundAsync(ct);

            return new CashFundDashboardResponse
            {
                TotalIn = fund.TotalIn,
                TotalOut = fund.TotalOut,
                CurrentBalance = fund.CurrentBalance,
                UpdatedAtUtc = fund.UpdatedAtUtc
            };
        }

        public async Task<CashFundTransactionResponse> TopUpAsync(
            CashFundTopUpRequest request,
            Guid createdByUserId,
            CancellationToken ct = default)
        {
            if (request.Amount <= 0) throw new ArgumentException("Amount must be > 0");
            if (string.IsNullOrWhiteSpace(request.Reason)) throw new ArgumentException("Reason is required");

            await using var trx = await _context.Database.BeginTransactionAsync(ct);

            var fund = await GetOrCreateFundAsync(ct);

            fund.TotalIn += request.Amount;
            fund.CurrentBalance += request.Amount;
            fund.UpdatedAtUtc = DateTime.UtcNow;

            var txEntity = new CashFundTransaction
            {
                Id = Guid.NewGuid(),
                CashFundId = fund.Id,
                Type = "Credit",
                Amount = request.Amount,
                Reason = request.Reason.Trim(),
                TransactionDate = request.TransactionDate ?? DateTime.UtcNow,
                BalanceAfter = fund.CurrentBalance,

                BeneficiaryEmployeeId = null,
                CreatedByUserId = createdByUserId
            };

            _context.CashFundTransactions.Add(txEntity);
            _context.CashFunds.Update(fund);

            await _context.SaveChangesAsync(ct);
            await trx.CommitAsync(ct);

            return new CashFundTransactionResponse
            {
                Id = txEntity.Id,
                CashFundId = fund.Id,
                Type = txEntity.Type,
                Amount = txEntity.Amount,
                BalanceAfter = txEntity.BalanceAfter,
                Reason = txEntity.Reason,
                TransactionDate = txEntity.TransactionDate,
                BeneficiaryEmployeeId = txEntity.BeneficiaryEmployeeId,
                CreatedByUserId = txEntity.CreatedByUserId,

                FundCurrentBalance = fund.CurrentBalance,
                FundTotalIn = fund.TotalIn,
                FundTotalOut = fund.TotalOut
            };
        }

        public async Task<CashFundTransactionResponse> ExpenseAsync(
    CashFundExpenseRequest request,
    Guid createdByUserId,
    CancellationToken ct = default)
        {
            if (request.Amount <= 0) throw new ArgumentException("Amount must be > 0");
            if (string.IsNullOrWhiteSpace(request.Reason)) throw new ArgumentException("Reason is required");

            // ✅ لو الموظف اتبعت فعلاً -> تحقق أنه موجود
            if (request.BeneficiaryEmployeeId.HasValue)
            {
                var beneficiaryExists = await _context.Employees
                    .AnyAsync(e => e.Id == request.BeneficiaryEmployeeId.Value, ct);

                if (!beneficiaryExists) throw new KeyNotFoundException("Beneficiary employee not found");
            }

            await using var trx = await _context.Database.BeginTransactionAsync(ct);

            var fund = await GetOrCreateFundAsync(ct);

            var newBalance = fund.CurrentBalance - request.Amount;
            if (newBalance < 0)
                throw new InvalidOperationException("Insufficient fund balance");

            fund.TotalOut += request.Amount;
            fund.CurrentBalance = newBalance;
            fund.UpdatedAtUtc = DateTime.UtcNow;

            var txEntity = new CashFundTransaction
            {
                Id = Guid.NewGuid(),
                CashFundId = fund.Id,
                Type = "Debit",
                Amount = request.Amount,
                Reason = request.Reason.Trim(),
                TransactionDate = request.TransactionDate ?? DateTime.UtcNow,
                BalanceAfter = fund.CurrentBalance,

                BeneficiaryEmployeeId = request.BeneficiaryEmployeeId,
                CreatedByUserId = createdByUserId
            };

            _context.CashFundTransactions.Add(txEntity);
            _context.CashFunds.Update(fund);

            await _context.SaveChangesAsync(ct);
            await trx.CommitAsync(ct);

            return new CashFundTransactionResponse
            {
                Id = txEntity.Id,
                CashFundId = fund.Id,
                Type = txEntity.Type,
                Amount = txEntity.Amount,
                BalanceAfter = txEntity.BalanceAfter,
                Reason = txEntity.Reason,
                TransactionDate = txEntity.TransactionDate,
                BeneficiaryEmployeeId = txEntity.BeneficiaryEmployeeId,
                CreatedByUserId = txEntity.CreatedByUserId,

                FundCurrentBalance = fund.CurrentBalance,
                FundTotalIn = fund.TotalIn,
                FundTotalOut = fund.TotalOut
            };
        }

        public async Task<PagedResult<object>> StatementAsync(
     CashFundStatementRequest request,
     CancellationToken ct = default)
        {
            if (request.PageNumber < 1) request.PageNumber = 1;
            if (request.PageSize < 1) request.PageSize = 20;

            var fund = await GetOrCreateFundAsync(ct);

            var q = _context.CashFundTransactions
                .AsNoTracking()
                .Where(x => x.CashFundId == fund.Id)
                .Include(x => x.BeneficiaryEmployee)
                .AsQueryable();

            if (request.FromDate.HasValue)
                q = q.Where(x => x.TransactionDate >= request.FromDate.Value);

            if (request.ToDate.HasValue)
                q = q.Where(x => x.TransactionDate <= request.ToDate.Value);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var s = request.Search.Trim();
                q = q.Where(x =>
                    x.Reason.Contains(s) ||
                    (x.BeneficiaryEmployee != null && x.BeneficiaryEmployee.Name.Contains(s)) ||
                    (x.BeneficiaryEmployee != null && x.BeneficiaryEmployee.CivilNumber != null &&
                     x.BeneficiaryEmployee.CivilNumber.Contains(s)));
            }

            var total = await q.CountAsync(ct);

            var rows = await q
                .OrderByDescending(x => x.TransactionDate)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new
                {
                    x.Id,
                    x.Type,

                    IsCredit = x.Type == "Credit",
                    IsDebit = x.Type == "Debit",
                    Direction = x.Type == "Credit" ? "إضافة" : "سحب",

                    x.Amount,
                    x.Reason,
                    x.TransactionDate,
                    x.BalanceAfter,

                    CreatedByUserId = x.CreatedByUserId,

                    Beneficiary = x.BeneficiaryEmployeeId == null ? null : new
                    {
                        x.BeneficiaryEmployeeId,
                        Name = x.BeneficiaryEmployee!.Name,
                        x.BeneficiaryEmployee.FileNo,
                        x.BeneficiaryEmployee.ProfileImagePath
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
    }
}