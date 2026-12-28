using System.Security.Claims;

namespace Common.Extension;
public static class ClaimsPrincipalExtension
{
    public static Claims? GetClaims(this ClaimsPrincipal claims)
    {
        var userId = claims?.FindFirst(ClaimType.UserId)?.Value;
        var mobile = claims?.FindFirst(ClaimType.Mobile)?.Value;
        var applicationId = claims?.FindFirst(ClaimType.ApplicationId)?.Value;
        var application = claims?.FindFirst(ClaimType.Application)?.Value;
        var permissions = claims?.FindFirst(ClaimType.Permissions)?.Value?.Split(',');

        return new Claims
        {
            UserId = long.TryParse(userId, out var id) ? id : null,
            Mobile = mobile,
            ApplicationId = long.TryParse(applicationId, out var appId) ? appId : null,
            Application = application,
            Permissions = permissions
        };
    }
}

public record Claims
{
    public long? UserId { get; set; }
    public string? Mobile { get; set; }
    public long? ApplicationId { get; set; }
    public string? Application { get; set; }
    public string[]? Permissions { get; set; }
}