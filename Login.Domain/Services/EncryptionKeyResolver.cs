using Login.Database.Data;
using Microsoft.Extensions.Configuration;
using DbEncryptionKey = Login.Database.Data.EncryptionKey;

namespace Login.Domain.Services
{
    public class EncryptionKeyResolver : IEncryptionKeyResolver
    {
        private readonly AppDbContext _db;
        private readonly IAesEncryptionService _aes;
        private readonly string _hardcodedKey;

        public EncryptionKeyResolver(AppDbContext db, IAesEncryptionService aes, IConfiguration config)
        {
            _db = db;
            _aes = aes;
            _hardcodedKey = config["Encryption:HardcodedKey"];
        }

        public ResolvedKey ResolveForRequest(string jwtTokenOrNull)
        {
            if (string.IsNullOrEmpty(jwtTokenOrNull))
            {
                return new ResolvedKey { Key = _hardcodedKey, IsPostLogin = false };
            }

            var tokenHash = HashToken(jwtTokenOrNull);

            var entry = _db.Set<DbEncryptionKey>()
                .Where(k => k.JwtTokenHash == tokenHash && k.IsActive)
                .OrderByDescending(k => k.CreatedAt)
                .FirstOrDefault();

            if (entry == null)
                throw new UnauthorizedAccessException("No active encryption key found for this session.");

            return new ResolvedKey { Key = entry.EncryptionKey1, IsPostLogin = true };
        }

        public string GenerateAndStoreDynamicKey(long userId, string jwtTokenHash, string sessionId)
        {
            var newKey = _aes.GenerateKey();

            var record = new DbEncryptionKey
            {
                UserId = userId,
                SessionId = sessionId,
                Iv = _aes.GenerateIv(), 
                KeyType = "DYNAMIC",
                JwtTokenHash = jwtTokenHash,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                IsActive = true,


                EncryptionKey1 = newKey
            };

            _db.Add(record);
            _db.SaveChanges();

            return newKey;
        }

        private static string HashToken(string token)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(token));
            return Convert.ToBase64String(bytes);
        }
    }
}