
namespace HR.IntegrationPlatform.DTO.Employees
{
    /// <summary>
    /// Данные сотрудника, получаемые из HR.ServiceA.
    /// </summary>
    public class EmployeeDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public int ExperienceMonths { get; set; }

        public decimal Salary { get; set; }

        public bool HasPromotionLast18Months { get; set; }

        public int OvertimePercent { get; set; }

        public int ManagerRating { get; set; }

        public int MonthsWithoutVacation { get; set; }
    }
}
