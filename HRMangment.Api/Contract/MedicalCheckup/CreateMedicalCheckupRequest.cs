namespace HRMangment.Api.Contract.MedicalCheckup;

public class CreateMedicalCheckupRequest
{
    public string EmployeeName { get; set; }
    public string Department { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public IFormFile? File { get; set; }
}