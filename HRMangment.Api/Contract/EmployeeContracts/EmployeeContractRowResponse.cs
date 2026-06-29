using HRMangment.Api.Contract.Common;
using HRMangment.Api.Contract.ExpiringDocument;

namespace HRMangment.Api.Contract.EmployeeContracts
{
    public class EmployeeContractRowResponse
    {
        public EmployeeBriefResponse Employee { get; set; } = new();
        public bool HasActiveContract { get; set; }
        public Guid? ContractId { get; set; }
        public DateTime? ContractCreatedAt { get; set; }
        public string? OriginalFileName { get; set; }
    }
}