namespace HR.IntegrationPlatform.DTO.Vacations
{
    /// <summary>
    /// Запрос на расчёт накопленных дней отпуска.
    /// </summary>
    public class VacationBalanceRequestDto
    {
        public int EmployeeId { get; set; }

        public DateTime HireDate { get; set; }

        public DateTime CalculationDate { get; set; }

        public decimal UsedVacationDays { get; set; }
    }

    /// <summary>
    /// Результат расчёта остатка дней отпуска.
    /// </summary>
    public class VacationBalanceResponseDto
    {
        public int EmployeeId { get; set; }

        public int FullMonthsWorked { get; set; }

        public decimal AccruedVacationDays { get; set; }

        public decimal UsedVacationDays { get; set; }

        public decimal RemainingVacationDays { get; set; }

        public DateTime CalculationDate { get; set; }
    }
}