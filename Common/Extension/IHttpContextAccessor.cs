using Microsoft.AspNetCore.Http;

namespace Common.Extension;
public static class IHttpContextAccessorExtension
{
    public static long? UserId(this IHttpContextAccessor accessor)
    {
        var user = accessor.HttpContext?.User;
        var userId= user?.FindFirst(ClaimType.UserId)?.Value;
        return long.TryParse(userId, out var id) ? id : null;
    }

    public static long? ApplicationId(this IHttpContextAccessor accessor)
    {
        var user = accessor.HttpContext?.User;
        var applicationId = user?.FindFirst(ClaimType.ApplicationId)?.Value;
        return long.TryParse(applicationId, out var id) ? id : null;
    }
}
