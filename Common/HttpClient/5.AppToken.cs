using System.Globalization;

namespace Common.HttpClient;

public partial class HttpClientService
{
    private static readonly TokenEntry Token = new();
    private async Task<string?> GetAppToken(string authUrl, string apiKey, CancellationToken cancellation)
    {
        var entry = Token;
        await entry.Lock.WaitAsync(cancellation);
        try
        {
            var valid = entry.Token != null && entry.Expiry > DateTime.UtcNow.AddMinutes(2);
            if (valid) return entry.Token!;

            var request= new HttpClientRequest(HttpMethod.Post, authUrl + "api/auth/app-login");
            request.Body = new { apiKey };
            var response = await Send<AppLoginResponse>(request, cancellation);

            if (response.IsSuccess)
            {
                entry.Token = response.Response!.Data.Token;
                var tokenExpiry = DateTimeOffset.ParseExact(response.Response.Data.TokenExpiry, "O", CultureInfo.InvariantCulture);
                entry.Expiry = tokenExpiry.UtcDateTime;

                return entry.Token;
            }

            return null;
        }
        finally { entry.Lock.Release(); }
    }

    private class TokenEntry
    {
        public SemaphoreSlim Lock { get; } = new(1, 1);
        public string? Token { get; set; }
        public DateTime Expiry { get; set; }
    }

    private record AppLoginResponse(LoginResponse Data);
    private record LoginResponse(string Token, string TokenExpiry);
}

