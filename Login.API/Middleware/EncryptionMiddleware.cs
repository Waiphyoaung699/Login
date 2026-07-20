using Login.Domain.Models;
using Login.Domain.Services;
using System.Text;
using System.Text.Json;

namespace Login.API.Middleware
{
    public class EncryptionMiddleware
    {
        private readonly RequestDelegate _next;

        public EncryptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IAesEncryptionService aes, IEncryptionKeyResolver resolver)
        {
            if (context.Request.Path.StartsWithSegments("/swagger"))
            {
                await _next(context);
                return;
            }

            string jwtToken = context.Request.Headers["Authorization"].ToString()?.Replace("Bearer ", "");
            var resolvedKey = resolver.ResolveForRequest(string.IsNullOrEmpty(jwtToken) ? null : jwtToken);

            bool requestWasEncrypted = false;

            if (context.Request.Method == "POST" || context.Request.Method == "PUT")
            {
                context.Request.EnableBuffering();
                using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;

                if (!string.IsNullOrWhiteSpace(body))
                {
                    var envelope = JsonSerializer.Deserialize<EncryptedEnvelope>(body);

                    if (!string.IsNullOrEmpty(envelope?.Payload) && !string.IsNullOrEmpty(envelope?.Iv))
                    {
                        var decryptedJson = aes.Decrypt(envelope.Payload, envelope.Iv, resolvedKey.Key);

                        var bytes = Encoding.UTF8.GetBytes(decryptedJson);
                        context.Request.Body = new MemoryStream(bytes);
                        context.Request.ContentLength = bytes.Length;
                        requestWasEncrypted = true;
                    }
                    else
                    {
                        var bytes = Encoding.UTF8.GetBytes(body);
                        context.Request.Body = new MemoryStream(bytes);
                        context.Request.ContentLength = bytes.Length;
                    }
                }
            }

            var originalBodyStream = context.Response.Body;
            using var newBodyStream = new MemoryStream();
            context.Response.Body = newBodyStream;

            await _next(context);

            newBodyStream.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(newBodyStream).ReadToEndAsync();

            context.Response.Body = originalBodyStream;

            if (!string.IsNullOrWhiteSpace(responseText))
            {
                if (requestWasEncrypted)
                {
                    var (cipherText, iv) = aes.Encrypt(responseText, resolvedKey.Key);
                    var responseEnvelope = new EncryptedEnvelope { Payload = cipherText, Iv = iv };
                    var finalJson = JsonSerializer.Serialize(responseEnvelope);

                    context.Response.ContentType = "application/json";
                    context.Response.ContentLength = Encoding.UTF8.GetByteCount(finalJson);
                    await context.Response.WriteAsync(finalJson);
                }
                else
                {
                    context.Response.ContentType = "application/json";
                    context.Response.ContentLength = Encoding.UTF8.GetByteCount(responseText);
                    await context.Response.WriteAsync(responseText);
                }
            }
        }
    }

    public static class EncryptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseEncryptionMiddleware(this IApplicationBuilder builder)
            => builder.UseMiddleware<EncryptionMiddleware>();
    }
} 