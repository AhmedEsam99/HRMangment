using HRMangment.Api.Pagnation;
using HRMangment.Api.Contract.Common;
using HRMangment.Api.Contract.EmployeeWalletTransaction;

namespace HRMangment.Api.Services.EmployeeWallet
{
    public interface IEmployeeWalletService
    {
        Task<PagedResult<object>> ListAllAsync(ListAllMoneyRequest request, CancellationToken ct = default);

        Task<WalletTransactionResponse> OpeningBalanceAsync(WalletChangeRequest request, CancellationToken ct = default);

        Task<WalletTransactionResponse> CreditAsync(WalletChangeRequest request, CancellationToken ct = default);

        Task<WalletTransactionResponse> DebitAsync(WalletChangeRequest request, CancellationToken ct = default);

        Task<WalletSummaryResponse> GetSummaryAsync(EmployeeSummaryRequest request, CancellationToken ct = default);

        Task<PagedResult<WalletTransactionResponse>> StatementAsync(PagedEmployeeStatementRequest request, CancellationToken ct = default);
    }
}