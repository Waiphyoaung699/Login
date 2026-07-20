using Login.Domain.Models;
using Login.Domain.Models.Requests;
using Login.Domain.Models.Responses;
using Login.Domain.Services;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Login.Domain.ApiClients
{
    public class AuthApiClient : IAuthApiClient
    {
        private readonly HttpClient _http;
        private readonly IAesEncryptionService _aes;
        private readonly string _hardcodedKey;
        private readonly string _apiBaseUrl;
        private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public AuthApiClient(HttpClient http, IAesEncryptionService aes, IConfiguration config)
        {
            _http = http;
            _aes = aes;
            _hardcodedKey = config["Encryption:HardcodedKey"]
                ?? throw new InvalidOperationException("Missing configuration: Encryption:HardcodedKey");
            _apiBaseUrl = config["Api:BaseUrl"]
                ?? throw new InvalidOperationException("Missing configuration: Api:BaseUrl");
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var (statusCode, decrypted) = await PostEncryptedAsync(request, "api/auth/login");

            if (string.IsNullOrEmpty(decrypted))
                throw new InvalidOperationException("The server returned an empty response. Please try again.");

            if (statusCode == 401)
                throw new UnauthorizedAccessException("Invalid email or password.");

            if (statusCode >= 400)
            {
                string message = TryExtractMessage(decrypted) ?? $"Server error (HTTP {statusCode}).";
                throw new InvalidOperationException(message);
            }

            return JsonSerializer.Deserialize<LoginResponse>(decrypted, _jsonOptions)
                ?? throw new InvalidOperationException("Failed to read server response.");
        }

        public async Task<LoginResponse> RegisterAsync(RegisterRequest request)
        {
            var (statusCode, decrypted) = await PostEncryptedAsync(request, "api/auth/register");

            if (string.IsNullOrEmpty(decrypted))
                throw new InvalidOperationException("The server returned an empty response. Please try again.");

            if (statusCode == 409)
                throw new InvalidOperationException("An account with this email already exists.");

            if (statusCode >= 400)
            {
                string message = TryExtractMessage(decrypted) ?? $"Server error (HTTP {statusCode}).";
                throw new InvalidOperationException(message);
            }

            return JsonSerializer.Deserialize<LoginResponse>(decrypted, _jsonOptions)
                ?? throw new InvalidOperationException("Failed to read server response.");
        }

        private static string TryExtractMessage(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("message", out var msgProp))
                    return msgProp.GetString();
            }
            catch { }
            return null;
        }

        public async Task<T> GetProfileAsync<T>(string jwtToken, string dynamicKey)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{_apiBaseUrl}/api/user/profile");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jwtToken);

            var response = await _http.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(responseBody))
                throw new InvalidOperationException("The server returned an empty profile response.");

            string json = TryDecryptResponse(responseBody, dynamicKey);

            return JsonSerializer.Deserialize<T>(json, _jsonOptions)
                ?? throw new InvalidOperationException("Failed to deserialize profile data.");
        }

        private string TryDecryptResponse(string responseBody, string key)
        {
            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                var root = doc.RootElement;

                if (root.TryGetProperty("Payload", out var payloadProp)
                 && root.TryGetProperty("Iv", out var ivProp)
                 && payloadProp.GetString() is string payload
                 && ivProp.GetString() is string iv
                 && !string.IsNullOrEmpty(payload)
                 && !string.IsNullOrEmpty(iv))
                {
                    return _aes.Decrypt(payload, iv, key);
                }
            }
            catch { }

            return responseBody;
        }

        private async Task<(int statusCode, string decrypted)> PostEncryptedAsync<TRequest>(TRequest requestBody, string route)
        {
            var json = JsonSerializer.Serialize(requestBody);
            var (cipherText, iv) = _aes.Encrypt(json, _hardcodedKey);
            var envelope = new EncryptedEnvelope { Payload = cipherText, Iv = iv };
            var content = new StringContent(JsonSerializer.Serialize(envelope), Encoding.UTF8, "application/json");

            var response = await _http.PostAsync($"{_apiBaseUrl}/{route}", content);
            var responseBody = await response.Content.ReadAsStringAsync();
            var statusCode = (int)response.StatusCode;

            if (string.IsNullOrWhiteSpace(responseBody))
                return (statusCode, null);

            try
            {
                var responseEnvelope = JsonSerializer.Deserialize<EncryptedEnvelope>(responseBody, _jsonOptions);
                if (responseEnvelope == null || string.IsNullOrEmpty(responseEnvelope.Payload) || string.IsNullOrEmpty(responseEnvelope.Iv))
                    return (statusCode, responseBody);

                var decrypted = _aes.Decrypt(responseEnvelope.Payload, responseEnvelope.Iv, _hardcodedKey);
                return (statusCode, decrypted);
            }
            catch
            {
                return (statusCode, responseBody);
            }
        }
    }
}