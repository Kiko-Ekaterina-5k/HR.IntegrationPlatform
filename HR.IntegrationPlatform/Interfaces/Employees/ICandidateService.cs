
using HR.IntegrationPlatform.DTO.Employees;

namespace HR.IntegrationPlatform.Interfaces.Employees
{
    public interface ICandidateService
    {
        Task<List<CandidateScoreResponseDto>?> ScoreAsync(
            ScoreRequestDto request,
            CancellationToken cancellationToken = default);
    }
}
