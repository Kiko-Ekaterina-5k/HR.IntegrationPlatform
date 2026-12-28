
namespace HR.IntegrationPlatform.DTO.Employees
{
    /// <summary>
    /// Результат анализа загрузки подразделения.
    /// </summary>
    public class DepartmentLoadResponseDto
    {
        public string Department { get; set; } = string.Empty;

        public List<WeekLoadDto> Weeks { get; set; } = new();
    }

    /// <summary>
    /// Показатели загрузки подразделения за неделю.
    /// </summary>
    public class WeekLoadDto
    {
        public string Week { get; set; } = string.Empty;

        public int Total { get; set; }

        public int OnVacation { get; set; }

        public int Sick { get; set; }

        public int BusinessTrip { get; set; }

        public int Working { get; set; }

        public double Load { get; set; }
    }
}
