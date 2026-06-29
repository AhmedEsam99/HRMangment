using HRMangment.Api.Data_Base;

namespace HRMangment.Api.Entities
{
    public class PasswordResetCode
    {
        public Guid Id { get; set; }

        public Guid AdminUserId { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string CodeHash { get; set; } = default!;
        public string Token { get; set; } = default!;
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation
        public AdminUser AdminUser { get; set; } = default!;
    }
}