
namespace HR.IntegrationPlatform.DTO.Employees
{
    /// <summary>
    /// Результат прогнозирования риска увольнения сотрудника.
    /// </summary>
    public class RiskForecastResponseDto
    {
        public int EmployeeId { get; set; }

        public double RiskScore { get; set; }

        public string RiskLevel { get; set; } = string.Empty;

        public string Recommendation { get; set; } = string.Empty;
    }
}
