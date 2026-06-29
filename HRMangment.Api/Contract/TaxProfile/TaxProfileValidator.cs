using System;
using HRMangment.Api.Contract.Certification;
using TaxProfileEntity = HRMangment.Api.Entities.TaxProfile;

namespace HRMangment.Api.Contract.TaxProfile
{
    public static class TaxProfileValidator
    {
        public static bool ValidateProfileName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && name.Length <= 200;
        }

        public static bool ValidateDates(DateTime startDate, DateTime endDate)
        {
            return startDate < endDate;
        }

        public static bool Validate(TaxProfileEntity profile, out string error)
        {
            if (profile == null)
            {
                error = "TaxProfile is required.";
                return false;
            }

            if (!ValidateProfileName(profile.ProfileName))
            {
                error = "ProfileName is required and must be max 200 characters.";
                return false;
            }

            if (!ValidateDates(profile.StartDate, profile.EndDate))
            {
                error = "EndDate must be after StartDate.";
                return false;
            }

            // تحقق من صحة كل الشهادات
            if (profile.Certificates != null)
            {
                foreach (var cert in profile.Certificates)
                {
                    if (!CertificateValidator.Validate(cert, out error))
                        return false;
                }
            }

            error = null;
            return true;
        }
    }
}