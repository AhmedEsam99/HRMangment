using HRMangment.Api.Contract.Common;
using HRMangment.Api.Contract.ExpiringDocument;

namespace HRMangment.Api.Contract.EmployeeWarnings
{
    public class EmployeeWarningsGroupResponse
    {
        public EmployeeBriefResponse Employee { get; set; } = new();

        public int WarningsCount { get; set; }
        public decimal TotalDeduction { get; set; }

        public DateTime? LastWarningDate { get; set; }
        public string? LastWarningReason { get; set; }
        public string? LastActionTaken { get; set; }
        public decimal? LastDeductionAmount { get; set; }

        public List<EmployeeWarningResponse> Warnings { get; set; } = new();
    }
}