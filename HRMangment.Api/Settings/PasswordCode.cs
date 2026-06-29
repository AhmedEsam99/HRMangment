namespace HRMangment.Api.Settings
{
    public class PasswordCode
    {
        public int MaxRequestsPerDay { get; set; } = 5;
        public int ExpiryMinutes { get; set; } = 10;
        public int CooldownSeconds { get; set; } = 60;
        public int CleanupAfterDays { get; set; } = 1;
    }
}