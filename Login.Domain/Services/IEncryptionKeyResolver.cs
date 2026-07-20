namespace Login.Domain.Services
{
    public class ResolvedKey
    {
        public string Key { get; set; }
        public bool IsPostLogin { get; set; }
    }

    public interface IEncryptionKeyResolver
    {
        ResolvedKey ResolveForRequest(string jwtTokenOrNull);
        string GenerateAndStoreDynamicKey(long userId, string jwtTokenHash, string sessionId);
    }
}