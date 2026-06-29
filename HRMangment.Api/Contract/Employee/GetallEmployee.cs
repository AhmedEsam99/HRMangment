namespace HRMangment.Api.Contract.Employee
{
    public class GetallEmployee
    {
        public string? search { get; set; }          // اسم الموظف
        public string? status { get; set; }          // Active / Inactive
        public string? departmentName { get; set; } // 👈 فلتر ديبارتمنت

        public int pageNumber { get; set; } = 1;
        public int pageSize { get; set; } = 8;
    }
}