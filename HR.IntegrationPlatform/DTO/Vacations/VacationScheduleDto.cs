namespace HR.IntegrationPlatform.DTO.Vacations
{
    public class ScheduleEmployeeDto
    {
        public int EmployeeId { get; set; }

        public int ExperienceMonths { get; set; }

        public List<int> DesiredMonths { get; set; } = new();

        public int Priority { get; set; }

        public int VacationDays { get; set; }
    }

    public class VacationScheduleRequestDto
    {
        public string Department { get; set; } = string.Empty;

        public int Year { get; set; }

        public List<ScheduleEmployeeDto> Employees { get; set; } = new();
    }

    public class VacationScheduleItemDto
    {
        public int EmployeeId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int VacationDays { get; set; }

        public int DesiredMonth { get; set; }

        public bool WishSatisfied { get; set; }
    }

    public class VacationScheduleResponseDto
    {
        public string Department { get; set; } = string.Empty;

        public int Year { get; set; }

        public List<VacationScheduleItemDto> Schedule { get; set; } = new();

        public double SatisfactionIndex { get; set; }

        public int ConflictsResolved { get; set; }

        public Dictionary<int, double> LoadByMonth { get; set; } = new();
    }
}