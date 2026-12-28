namespace HR.IntegrationPlatform.DTO.Vacations
{
    /// <summary>
    /// Запрос на расчёт денежного резерва на оплату отпуска.
    /// </summary>
    public class VacationReserveRequestDto
    {
        public int EmployeeId { get; set; }

        public decimal RemainingVacationDays { get; set; }

        public decimal AverageDailyEarnings { get; set; }
    }

    /// <summary>
    /// Результат расчёта денежного резерва.
    /// </summary>
    public class VacationReserveResponseDto
    {
        public int EmployeeId { get; set; }

        public decimal RemainingVacationDays { get; set; }

        public decimal AverageDailyEarnings { get; set; }

        public decimal VacationReserve { get; set; }
    }
}