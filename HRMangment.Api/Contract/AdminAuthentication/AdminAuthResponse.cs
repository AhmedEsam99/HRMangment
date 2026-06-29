namespace HRMangment.Api.Contract.AdminAuthentication
{
    public class AdminAuthResponse
    {
        public Guid Id { get; init; } = default!;
        public string Username { get; init; } = default!;
        public string Email { get; init; } = default!;
        public string Token { get; init; } = default!;
        public int ExpiresIn { get; init; }

        public AdminAuthResponse(Guid id, string userName, string email, string token, int expiresIn)
        {
            Id = id;
            Username = userName;
            Email = email;
            Token = token;
            ExpiresIn = expiresIn;
        }
    }
}