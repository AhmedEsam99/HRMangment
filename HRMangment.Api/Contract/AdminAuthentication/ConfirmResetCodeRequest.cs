namespace HRMangment.Api.Contract.AdminAuthentication
{
    public class ConfirmResetCodeRequest
    {
        public string Token { get; set; } = default!;
        public string Code { get; set; } = default!;
    }
}