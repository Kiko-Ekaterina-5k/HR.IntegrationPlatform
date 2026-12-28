
namespace HR.IntegrationPlatform.DTO.Payroll
{
    public class SalaryRequestDto
    {
        public int EmployeeId { get; set; }
        public string Month { get; set; } = string.Empty;
        public decimal BaseSalary { get; set; }
        public decimal KpiScore { get; set; }
        public decimal ExperienceCoef { get; set; }
        public decimal DepartmentCoef { get; set; }
        public int Children { get; set; }
        public decimal CumulativeIncome { get; set; }
    }
}
