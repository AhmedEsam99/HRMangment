namespace HRMangment.Api.Contract.MedicalCheckup
{
    public class GetPagedMedicalCheckupRequest
    {
        public string? Search { get; set; }           // نص البحث على اسم الموظف
        public string? Status { get; set; }           // Available / NotAvailable
        public string? DepartmentName { get; set; }   // اسم القسم
        public int PageNumber { get; set; } = 1;      // صفحة افتراضية
        public int PageSize { get; set; } = 10;       // حجم الصفحة افتراضي
    }
}
