
namespace HR.IntegrationPlatform.DTO.Employees
{
    public class ScoreRequestDto
    {
        public List<CandidateDto> Candidates { get; set; } = new();

        public int RequiredExperience { get; set; } = 5;

        public string RequiredEducation { get; set; } = "высшее";

        public decimal MaxSalary { get; set; } = 100000;
    }
}
