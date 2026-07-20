namespace Login.Domain.Models.Responses
{
    public class LoginResponse
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string ProfileImage { get; set; }
        public string Token { get; set; }
        public string EncryptionKey { get; set; }
    }
}