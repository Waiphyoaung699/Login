using Login.Domain.Models.Requests;
using Login.Domain.Models.Responses;

namespace Login.Domain.ApiClients
{
    public interface IAuthApiClient
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<LoginResponse> RegisterAsync(RegisterRequest request);
        Task<T> GetProfileAsync<T>(string jwtToken, string dynamicKey);
    }
}