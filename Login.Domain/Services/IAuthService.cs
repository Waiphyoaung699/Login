using Login.Domain.Models.Requests;
using Login.Domain.Models.Responses;

namespace Login.Domain.Services
{
    public interface IAuthService
    {
        LoginResponse Login(LoginRequest request, string sessionId);
        LoginResponse Register(RegisterRequest request, string sessionId);
    }
}