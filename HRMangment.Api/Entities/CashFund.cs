namespace HRMangment.Api.Entities
{
    public class CashFund
    {
        public Guid Id { get; set; }
        public decimal CurrentBalance { get; set; }
        public decimal TotalIn { get; set; }
        public decimal TotalOut { get; set; }
        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

        public ICollection<CashFundTransaction> Transactions { get; set; } = new List<CashFundTransaction>();
    }
}