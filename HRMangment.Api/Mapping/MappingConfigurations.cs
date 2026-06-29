using Mapster;
using System.Globalization;
using HRMangment.Api.Entities;
using HRMangment.Api.Contracte.Employee;
using HRMangment.Api.Contract.HotelFiles;

namespace HRMangment.Api.Mapping
{
    public class MappingConfigurations : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            #region <CreateEmployeeRequest, Employee>

            config.NewConfig<CreateEmployeeFormRequest, Employee>()
                .Map(dest => dest.Id, src => Guid.NewGuid())
                .Map(dest => dest.Status, src => "Active")
                .Map(dest => dest.Name, src => src.Name.Trim())
                .Map(dest => dest.Nationality, src => src.Nationality ?? "Unknown");

            #endregion <CreateEmployeeRequest, Employee>

            #region <UpdateEmployeeRequest, Employee>

            config.NewConfig<UpdateEmployeeFormRequest, Employee>()
      .Ignore(dest => dest.DepartmentId)
      .Ignore(dest => dest.PositionId)
      .Ignore(dest => dest.CompanyId)

      .Ignore(dest => dest.DepartmentName)
      .Ignore(dest => dest.PositionName)
      .Ignore(dest => dest.CompanyName)

      .Map(dest => dest.Name, src => src.Name.Trim())
      .Map(dest => dest.HiringDate, src => src.HiringDate)
      .Map(dest => dest.BasicSalary, src => src.BasicSalary)
      .Map(dest => dest.PassportNumber, src => src.PassportNumber)
      .Map(dest => dest.PassportExpiryDate, src => src.PassportExpiryDate)
      .Map(dest => dest.ResidencyNumber, src => src.ResidencyNumber)
      .Map(dest => dest.ResidencyExpiryDate, src => src.ResidencyExpiryDate)
      .Map(dest => dest.Nationality, src => src.Nationality ?? "Unknown")
      .Map(dest => dest.CivilNumber, src => src.CivilNumber)
      .Map(dest => dest.DateOfBirth, src => src.DateOfBirth)
      .Map(dest => dest.PassportInOutStatus, src => src.PassportInOutStatus)
      .Map(dest => dest.Notes, src => src.Notes)
      .Map(dest => dest.BackFromVacationDate, src => src.BackFromVacationDate)
      .Map(dest => dest.Status, src => src.Status);

            #endregion <UpdateEmployeeRequest, Employee>

            config.NewConfig<HotelFile, HotelFileResponse>()
      .Map(d => d.FileUrl, s => string.IsNullOrWhiteSpace(s.FilePath) ? null : "/" + s.FilePath.TrimStart('/', '\\'))
      .Map(d => d.CreatedAt, s => s.CreatedAt.ToString("dd/MM/yyyy hh:mm tt", new CultureInfo("ar-EG")));

            #region <Employee, EmployeeResponse>

            config.NewConfig<Employee, EmployeeResponse>()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.Name, src => src.Name)
                .Map(dest => dest.Status, src => src.Status)
                .Map(dest => dest.DepartmentId, src => src.DepartmentId)
                .Map(dest => dest.DepartmentName, src => src.Department != null ? src.Department.Name : null)
                .Map(dest => dest.PositionId, src => src.PositionId)
                .Map(dest => dest.PositionName, src => src.Position != null ? src.Position.Name : null)
                .Map(dest => dest.CompanyId, src => src.CompanyId)
                .Map(dest => dest.CompanyName, src => src.Company != null ? src.Company.Name : null)
                .Map(dest => dest.HiringDate, src => src.HiringDate)
                .Map(dest => dest.BasicSalary, src => src.BasicSalary)
                .Map(dest => dest.PassportNumber, src => src.PassportNumber)
                .Map(dest => dest.PassportExpiryDate, src => src.PassportExpiryDate)
                .Map(dest => dest.ResidencyNumber, src => src.ResidencyNumber)
                .Map(dest => dest.ResidencyExpiryDate, src => src.ResidencyExpiryDate)
                .Map(dest => dest.Nationality, src => src.Nationality)
                .Map(dest => dest.CivilNumber, src => src.CivilNumber)
                .Map(dest => dest.DateOfBirth, src => src.DateOfBirth)
                .Map(dest => dest.PassportInOutStatus, src => src.PassportInOutStatus)
                .Map(dest => dest.Notes, src => src.Notes)
                .Map(dest => dest.BackFromVacationDate, src => src.BackFromVacationDate);

            #endregion <Employee, EmployeeResponse>
        }
    }
}