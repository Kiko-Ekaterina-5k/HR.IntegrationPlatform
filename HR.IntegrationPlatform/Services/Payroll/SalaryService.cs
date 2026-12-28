
using HR.IntegrationPlatform.Configuration;
using HR.IntegrationPlatform.DTO.Payroll;
using HR.IntegrationPlatform.Interfaces.Common;
using HR.IntegrationPlatform.Interfaces.Payroll;
using Microsoft.Extensions.Options;

namespace HR.IntegrationPlatform.Services.Payroll
{
    public class SalaryService : ISalaryService
    {
        private readonly IApiClient _apiClient;
        private readonly ServiceEndpointsOptions _options;

        public SalaryService(
            IApiClient apiClient,
            IOptions<ServiceEndpointsOptions> options)
        {
            _apiClient = apiClient;
            _options = options.Value;
        }

        // Расчёт заработной платы
        public async Task<SalaryResponseDto?> CalculateAsync(
            SalaryRequestDto request,
            CancellationToken cancellationToken = default)
        {
            string url =
                $"{_options.PayrollApi.TrimEnd('/')}/api/Salary/calculate";

            return await _apiClient.PostAsync<
                SalaryRequestDto,
                SalaryResponseDto>(
                    url,
                    request,
                    cancellationToken);
        }

        // Получение истории расчётов сотрудника
        public async Task<List<SalaryResponseDto>?> GetHistoryAsync(
            int employeeId,
            CancellationToken cancellationToken = default)
        {
            string url =
                $"{_options.PayrollApi.TrimEnd('/')}/api/Salary/history/{employeeId}";

            return await _apiClient.GetAsync<List<SalaryResponseDto>>(
                url,
                cancellationToken);
        }
    }
}
