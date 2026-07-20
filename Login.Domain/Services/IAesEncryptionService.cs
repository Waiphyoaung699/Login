namespace Login.Domain.Services
{
    public interface IAesEncryptionService
    {
        (string CipherText, string Iv) Encrypt(string plainText, string base64Key);
        string Decrypt(string cipherTextBase64, string ivBase64, string base64Key);
        string GenerateIv();
        string GenerateKey();
    }
}