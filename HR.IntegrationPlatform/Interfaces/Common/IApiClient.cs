
namespace HR.IntegrationPlatform.Interfaces.Common
{
    public interface IApiClient
    {
        Task<TResponse?> GetAsync<TResponse>(
            string url,
            CancellationToken cancellationToken = default);

        Task<TResponse?> PostAsync<TRequest, TResponse>(
            string url,
            TRequest data,
            CancellationToken cancellationToken = default);
    }
}
