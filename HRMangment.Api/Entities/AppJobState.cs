namespace HRMangment.Api.Entities
{
    public class AppJobState
    {
        public string Id { get; set; } = default!;
        public DateTime? LastRunUtc { get; set; }
    }
}