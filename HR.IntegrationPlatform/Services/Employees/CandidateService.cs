
using HR.IntegrationPlatform.Configuration;
using HR.IntegrationPlatform.DTO.Employees;
using HR.IntegrationPlatform.Interfaces.Common;
using HR.IntegrationPlatform.Interfaces.Employees;
using Microsoft.Extensions.Options;

namespace HR.IntegrationPlatform.Services.Employees
{
    public class CandidateService : ICandidateService
    {
        private readonly IApiClient _apiClient;
        private readonly string _baseUrl;

        public CandidateService(
            IApiClient apiClient,
            IOptions<ServiceEndpointsOptions> options)
        {
            _apiClient = apiClient;
            _baseUrl = options.Value.ServiceAApi.TrimEnd('/');
        }

        // Оценка и ранжирование кандидатов
        public async Task<List<CandidateScoreResponseDto>?> ScoreAsync(
            ScoreRequestDto request,
            CancellationToken cancellationToken = default)
        {
            return await _apiClient.PostAsync<
                ScoreRequestDto,
                List<CandidateScoreResponseDto>>(
                $"{_baseUrl}/api/Candidates/score",
                request,
                cancellationToken);
        }
    }
}
