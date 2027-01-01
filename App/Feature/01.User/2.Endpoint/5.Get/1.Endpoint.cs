using App.Domain;

namespace App.Endpoint;

public class UserGet(AppDbContext db) : FastEndpointWithoutRequest<UserGetResponse>
{
    public override void Configure()
    {
        Get("user/{id}");
        PermissionsByEndpointName();
    }

    public override async Task HandleAsync(CancellationToken cancellation)
    {
        var id = Route<long>("id");
        var user = await db.Set<User>().SingleAsync(x=>x.Id==id,cancellation);

        await Send.Success(new UserGetResponse(user), Message.Get, cancellation);
    }
}
