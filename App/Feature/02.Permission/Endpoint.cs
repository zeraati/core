using Common.Auth;

namespace App.Feature.InternalTrade;

public class PermissionUpdate(AuthService authService, EndpointDataSource dataSource) : EndpointWithoutRequest
{
    public override void Configure()
    {
        Post("permisson");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CancellationToken cancellation)
    {
        await authService.SyncPermissions(AppConfig.AuthUrl, AppConfig.ApiKey, dataSource, cancellation);
        await Send.Success(Message.Successful, null, cancellation);
    }
}
