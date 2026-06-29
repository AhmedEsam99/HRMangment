using System;
using HRMangment.Api.Abstractions.Enums;
using TaxProfileEntity = HRMangment.Api.Entities.TaxProfile;

namespace HRMangment.Api.Contract.Certification
{
    public static class StatusValidator
    {
        // تحدد الحالة حسب تاريخ الانتهاء
        public static CertificateStatus CalculateStatus(DateTime? endDate)
        {
            if (!endDate.HasValue)
                return CertificateStatus.Active;

            var now = DateTime.Now;

            if (now < endDate.Value.AddDays(-7))
                return CertificateStatus.Active;

            if (now >= endDate.Value.AddDays(-7) && now <= endDate.Value)
                return CertificateStatus.comingToEnd;

            return CertificateStatus.Expired;
        }

        // تحديث حالة سجل ضريبي والشهادات التابعة له
        public static void RefreshStatus(TaxProfileEntity profile)
        {
            ArgumentNullException.ThrowIfNull(profile);

            profile.Status = CalculateStatus(profile.EndDate);

            if (profile.Certificates != null)
            {
                foreach (var cert in profile.Certificates)
                {
                    cert.Status = CalculateStatus(cert.EndDate);
                }
            }
        }
    }
}