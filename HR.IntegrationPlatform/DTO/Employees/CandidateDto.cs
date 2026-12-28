
namespace HR.IntegrationPlatform.DTO.Employees
{
    /// <summary>
    /// Данные кандидата для передачи в HR.ServiceA.
    /// </summary>
    public class CandidateDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public int ExperienceYears { get; set; }

        public string Education { get; set; } = string.Empty;

        public int SkillsMatchPercent { get; set; }

        public decimal SalaryExpectation { get; set; }

        public int RecommendationsScore { get; set; }
    }
}
