using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Common
{
    public static class DocumentRules
    {
        public static readonly HashSet<EmployeeDocumentType> ExpirableUploadTypes = new()
        {
            EmployeeDocumentType.PassportImage,
            EmployeeDocumentType.VisaImage,
            EmployeeDocumentType.ResidencyImage,
            EmployeeDocumentType.MedicalReportFile,
        };

        public static bool RequiresExpiry(EmployeeDocumentType type)
            => ExpirableUploadTypes.Contains(type);
    }
}