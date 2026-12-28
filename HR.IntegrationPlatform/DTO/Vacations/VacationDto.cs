namespace HR.IntegrationPlatform.DTO.Vacations
{
    /// <summary>
    /// Данные заявки на отпуск.
    /// </summary>
    public class VacationDto
    {
        public int Id { get; set; }

        /// <summary>
        /// Общий идентификатор сотрудника из HR.ServiceA.
        /// </summary>
        public int EmployeeId { get; set; }

        public string Department { get; set; } = string.Empty;

        public int ExperienceMonths { get; set; }

        public int DesiredMonth { get; set; }

        public int VacationDays { get; set; }

        public int Priority { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; }
    }
}
