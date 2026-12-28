using HR.IntegrationPlatform.DTO.Vacations;

namespace HR.IntegrationPlatform.Interfaces.Vacations
{
    public interface IVacationService
    {
        Task<List<VacationDto>?> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<VacationDto?> CreateAsync(
            VacationDto vacation,
            CancellationToken cancellationToken = default);

        Task<VacationScheduleResponseDto?> BuildScheduleAsync(
            VacationScheduleRequestDto request,
            CancellationToken cancellationToken = default);

        Task<VacationBalanceResponseDto?> CalculateBalanceAsync(
            VacationBalanceRequestDto request,
            CancellationToken cancellationToken = default);

        Task<VacationReserveResponseDto?> CalculateReserveAsync(
            VacationReserveRequestDto request,
            CancellationToken cancellationToken = default);
    }
}