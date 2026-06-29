using HRMangment.Api.Pagnation;
using HRMangment.Api.Contract.CashFund;

namespace HRMangment.Api.Services.CashFundService
{
    public interface ICashFundService
    {
        Task<CashFundDashboardResponse> GetDashboardAsync(CancellationToken ct = default);

        Task<CashFundTransactionResponse> TopUpAsync(
            CashFundTopUpRequest request,
            Guid createdByUserId,
            CancellationToken ct = default);

        Task<CashFundTransactionResponse> ExpenseAsync(
            CashFundExpenseRequest request,
            Guid createdByUserId,
            CancellationToken ct = default);

        Task<PagedResult<object>> StatementAsync(
            CashFundStatementRequest request,
            CancellationToken ct = default);
    }
}