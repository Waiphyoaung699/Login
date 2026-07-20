namespace Login.Domain.Services
{
    public interface IJwtService
    {
        string GenerateToken(long userId, string email);
    }
}