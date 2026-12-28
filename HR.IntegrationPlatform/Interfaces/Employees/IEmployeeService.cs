
using HR.IntegrationPlatform.DTO.Employees;

namespace HR.IntegrationPlatform.Interfaces.Employees
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>?> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<EmployeeDto?> AddAsync(
            EmployeeDto employee,
            CancellationToken cancellationToken = default);

        Task<RiskForecastResponseDto?> ForecastAsync(
            EmployeeDto employee,
            CancellationToken cancellationToken = default);
    }
}
