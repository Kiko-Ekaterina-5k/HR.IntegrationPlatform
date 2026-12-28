namespace HR.IntegrationPlatform.DTO.Employees
{
    /// <summary>
    /// Данные для расчёта загрузки подразделения.
    /// </summary>
    public class LoadRequestDto
    {
        public string Department { get; set; } = string.Empty;

        public int TotalEmployees { get; set; }

        public int Year { get; set; } = DateTime.UtcNow.Year;

        public List<WeekLoadDto> Absences { get; set; } = new();
    }
}