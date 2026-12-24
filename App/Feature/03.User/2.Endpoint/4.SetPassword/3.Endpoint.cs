using App.Domain;

namespace App.Endpoint;

public class UserSetPassword(AppDbContext db) : FastEndpoint<UserSetPasswordRequest>
{
    public override void Configure()
    {
        Put("user/password");
        PreProcessor<UserSetPasswordValidator>();
        PermissionsByEndpointName();
    }

    public override async Task HandleAsync(UserSetPasswordRequest request, CancellationToken cancellation)
    {
        var user = await db.Set<User>().SingleAsync(x => x.Id == request.Id, cancellation);
        user.ChangePassword(request.Password);
        await db.SaveChangesAsync(cancellation);
        await Send.Success(Message.Updated, cancellation);
    }
}
