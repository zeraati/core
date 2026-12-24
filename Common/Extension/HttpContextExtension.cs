using Microsoft.AspNetCore.Http;

using System.Net.Http.Headers;

namespace Common.Extension;

public static class HttpContextExtension
{
    public static string? Token(this HttpContext context)
    {
        var isBearer = AuthenticationHeaderValue.TryParse(context.Request.Headers.Authorization.ToString(), out var authorization)
            && string.Equals(authorization.Scheme, Authentication.JwtBearerScheme, StringComparison.OrdinalIgnoreCase);
        return isBearer ? authorization?.Parameter : null;
    }

    public static string? ApiKey(this HttpContext context)
        => context.Request.Headers["x-api-key"].ToString();
}
