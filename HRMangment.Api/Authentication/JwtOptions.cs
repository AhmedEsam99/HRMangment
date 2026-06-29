namespace HRMangment.Api.Authentication
{
    public class JwtOptions
    {
        public static string sectionName = "Jwt";

        [Required]
        public string key { get; init; } = string.Empty;

        [Required]
        public string issuer { get; init; } = string.Empty;

        [Required]
        public string audience { get; init; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int expiryMinutes { get; init; }
    }
}