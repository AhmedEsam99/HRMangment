using System;
using HRMangment.Api.Entities;
using HRMangment.Api.Abstractions.Enums;

namespace HRMangment.Api.Contract.Certification
{
    public static class CertificateValidator
    {
        public static bool ValidateType(CertificateType type)
        {
            return Enum.IsDefined(typeof(CertificateType), type);
        }

        public static bool ValidateDates(DateTime start, DateTime end)
        {
            return start < end;
        }

        public static bool Validate(Certificate certificate, out string error)
        {
            if (!ValidateType(certificate.CertificateName))
            {
                error = "Invalid Certificate Type.";
                return false;
            }

            if (!ValidateDates(certificate.StartDate, certificate.EndDate))
            {
                error = "EndDate must be after StartDate.";
                return false;
            }

            error = null;
            return true;
        }
    }
}