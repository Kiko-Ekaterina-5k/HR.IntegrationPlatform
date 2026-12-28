
namespace HR.IntegrationPlatform.DTO.Employees
{
    /// <summary>
    /// Результат оценки кандидата.
    /// </summary>
    public class CandidateScoreResponseDto
    {
        public int CandidateId { get; set; }

        public double Score { get; set; }

        public string Reason { get; set; } = string.Empty;
    }
}
