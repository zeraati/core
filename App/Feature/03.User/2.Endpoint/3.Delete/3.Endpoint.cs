using App.Domain;

namespace App.Endpoint;

public class UserDelete(AppDbContext db) : FastEndpoint<UserDeleteRequest>
{
    public override void Configure()
    {
        Delete("user/{id}");
        PreProcessor<UserDeleteValidator>();
        PermissionsByEndpointName();
    }

    public override async Task HandleAsync(UserDeleteRequest request, CancellationToken cancellation)
    {
        var user = await db.Set<User>().SingleOrDefaultAsync(x => x.Id == request.Id, cancellation);
        if (user == null)
        {
            await HttpContext.Response.Failed(Message.CheckInput, [new ApiError(Message.NotFound(Message.UserId), request.Id)], cancellation);
            return;
        }

        db.Set<User>().Remove(user);
        await db.SaveChangesAsync(cancellation);
        await Send.Success(Message.Deleted, cancellation);
    }
}
