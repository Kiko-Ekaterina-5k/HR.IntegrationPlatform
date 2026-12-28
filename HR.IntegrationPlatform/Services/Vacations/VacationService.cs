using HR.IntegrationPlatform.Configuration;
using HR.IntegrationPlatform.DTO.Vacations;
using HR.IntegrationPlatform.Interfaces.Common;
using HR.IntegrationPlatform.Interfaces.Vacations;
using Microsoft.Extensions.Options;

namespace HR.IntegrationPlatform.Services.Vacations
{
    public class VacationService : IVacationService
    {
        private readonly IApiClient _apiClient;
        private readonly ServiceEndpointsOptions _options;

        public VacationService(
            IApiClient apiClient,
            IOptions<ServiceEndpointsOptions> options)
        {
            _apiClient = apiClient;
            _options = options.Value;
        }

        public async Task<List<VacationDto>?> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            string url =
                $"{_options.VacationsApi.TrimEnd('/')}/api/Vacations";

            return await _apiClient.GetAsync<List<VacationDto>>(
                url,
                cancellationToken);
        }

        public async Task<VacationDto?> CreateAsync(
            VacationDto vacation,
            CancellationToken cancellationToken = default)
        {
            string url =
                $"{_options.VacationsApi.TrimEnd('/')}/api/Vacations";

            return await _apiClient.PostAsync<VacationDto, VacationDto>(
                url,
                vacation,
                cancellationToken);
        }

        public async Task<VacationScheduleResponseDto?> BuildScheduleAsync(
            VacationScheduleRequestDto request,
            CancellationToken cancellationToken = default)
        {
            string url =
                $"{_options.VacationsApi.TrimEnd('/')}/api/Vacations/schedule";

            return await _apiClient.PostAsync<
                VacationScheduleRequestDto,
                VacationScheduleResponseDto>(
                    url,
                    request,
                    cancellationToken);
        }

        // Расчёт остатка дней отпуска
        public async Task<VacationBalanceResponseDto?> CalculateBalanceAsync(
            VacationBalanceRequestDto request,
            CancellationToken cancellationToken = default)
        {
            string url =
                $"{_options.VacationsApi.TrimEnd('/')}/api/VacationBalance";

            return await _apiClient.PostAsync<
                VacationBalanceRequestDto,
                VacationBalanceResponseDto>(
                    url,
                    request,
                    cancellationToken);
        }

        // Расчёт денежного резерва на оплату отпуска
        public async Task<VacationReserveResponseDto?> CalculateReserveAsync(
            VacationReserveRequestDto request,
            CancellationToken cancellationToken = default)
        {
            string url =
                $"{_options.VacationsApi.TrimEnd('/')}/api/VacationReserve";

            return await _apiClient.PostAsync<
                VacationReserveRequestDto,
                VacationReserveResponseDto>(
                    url,
                    request,
                    cancellationToken);
        }
    }
}