
using HR.IntegrationPlatform.DTO.Payroll;

namespace HR.IntegrationPlatform.Interfaces.Payroll
{
    public interface ISalaryService
    {
        Task<SalaryResponseDto?> CalculateAsync(
            SalaryRequestDto request,
            CancellationToken cancellationToken = default);

        Task<List<SalaryResponseDto>?> GetHistoryAsync(
            int employeeId,
            CancellationToken cancellationToken = default);
    }
}
