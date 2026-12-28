
using HR.IntegrationPlatform.DTO.Employees;

namespace HR.IntegrationPlatform.Interfaces.Employees
{
    public interface ILoadService
    {
        Task<DepartmentLoadResponseDto?> CalculateAsync(
            LoadRequestDto request,
            CancellationToken cancellationToken = default);
    }
}
