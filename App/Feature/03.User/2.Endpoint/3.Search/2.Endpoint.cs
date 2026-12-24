using App.Domain;
using Common.Extension;

namespace App.Endpoint;

public class UserSearch(AppDbContext db) : FastEndpoint<UserSearchRequest, UserGetResponse[]>
{
    public override void Configure()
    {
        Get("user/search");
        PermissionsByEndpointName();
    }

    public override async Task HandleAsync(UserSearchRequest request, CancellationToken cancellation)
    {
        var users = await db.Set<User>()
            .WhereIf(request.FirstName.Empty()==false,x=> x.FirstName.Contains(request.FirstName!))
            .WhereIf(request.LastName.Empty()==false,x=> x.LastName.Contains(request.LastName!))
            .WhereIf(request.Mobile.Empty()==false,x=> x.Mobile.Contains(request.Mobile!))
            .Select(x => new UserGetResponse(x)).ToArrayAsync(cancellation);

        await Send.Success(users, Message.Get, cancellation);
    }
}
