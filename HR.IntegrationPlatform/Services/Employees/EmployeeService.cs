
using HR.IntegrationPlatform.Configuration;
using HR.IntegrationPlatform.DTO.Employees;
using HR.IntegrationPlatform.Interfaces.Common;
using HR.IntegrationPlatform.Interfaces.Employees;
using Microsoft.Extensions.Options;

namespace HR.IntegrationPlatform.Services.Employees
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IApiClient _apiClient;
        private readonly string _baseUrl;

        public EmployeeService(
            IApiClient apiClient,
            IOptions<ServiceEndpointsOptions> options)
        {
            _apiClient = apiClient;
            _baseUrl = options.Value.ServiceAApi.TrimEnd('/');
        }

        // Получение списка сотрудников
        public async Task<List<EmployeeDto>?> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _apiClient.GetAsync<List<EmployeeDto>>(
                $"{_baseUrl}/api/Employees",
                cancellationToken);
        }

        // Добавление сотрудника
        public async Task<EmployeeDto?> AddAsync(
            EmployeeDto employee,
            CancellationToken cancellationToken = default)
        {
            return await _apiClient.PostAsync<EmployeeDto, EmployeeDto>(
                $"{_baseUrl}/api/Employees",
                employee,
                cancellationToken);
        }

        // Прогноз риска увольнения сотрудника
        public async Task<RiskForecastResponseDto?> ForecastAsync(
            EmployeeDto employee,
            CancellationToken cancellationToken = default)
        {
            return await _apiClient.PostAsync<EmployeeDto, RiskForecastResponseDto>(
                $"{_baseUrl}/api/Employees/forecast",
                employee,
                cancellationToken);
        }
    }
}
