
namespace HR.IntegrationPlatform.Models.Common
{
    public class ServiceStatus
    {
        public string ServiceName { get; set; } = string.Empty;

        public bool IsAvailable { get; set; }

        public string Message { get; set; } = string.Empty;

        public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
    }
}
