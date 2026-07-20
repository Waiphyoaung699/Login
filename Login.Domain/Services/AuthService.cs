using Login.Domain.Models.Requests;
using Login.Domain.Models.Responses;
using Login.Database.Data;

namespace Login.Domain.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IJwtService _jwtService;
        private readonly IEncryptionKeyResolver _keyResolver;

        public AuthService(AppDbContext db, IJwtService jwtService, IEncryptionKeyResolver keyResolver)
        {
            _db = db;
            _jwtService = jwtService;
            _keyResolver = keyResolver;
        }

        public LoginResponse Login(LoginRequest request, string sessionId)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == request.Email);
            if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid credentials.");

            return IssueTokenAndKey(user, sessionId);
        }

        public LoginResponse Register(RegisterRequest request, string sessionId)
        {
            using var transaction = _db.Database.BeginTransaction();
            try
            {
                var existing = _db.Users.FirstOrDefault(u => u.Email == request.Email);
                if (existing != null)
                    throw new InvalidOperationException("An account with this email already exists.");

                var newUser = new User
                {
                    Name = request.Name,
                    Email = request.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _db.Users.Add(newUser);
                _db.SaveChanges();

                var result = IssueTokenAndKey(newUser, sessionId);

                transaction.Commit();
                return result;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        private LoginResponse IssueTokenAndKey(User user, string sessionId)
        {
            var token = _jwtService.GenerateToken(user.Id, user.Email);
            var tokenHash = HashToken(token);
            var dynamicKey = _keyResolver.GenerateAndStoreDynamicKey(user.Id, tokenHash, sessionId);

            return new LoginResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                ProfileImage = user.ProfileImage,
                Token = token,
                EncryptionKey = dynamicKey
            };
        }

        private bool VerifyPassword(string plain, string hash)
            => BCrypt.Net.BCrypt.Verify(plain, hash);

        private static string HashToken(string token)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(token));
            return Convert.ToBase64String(bytes);
        }
    }
}