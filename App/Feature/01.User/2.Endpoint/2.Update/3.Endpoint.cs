using App.Domain;
using Microsoft.Data.SqlClient;

namespace App.Endpoint;

public class UserUpdate(AppDbContext db, ILogger<UserUpdate> logger) : FastEndpoint<UserUpdateRequest>
{
    public override void Configure()
    {
        Put("user");
        PreProcessor<UserUpdateValidator>();
        PermissionsByEndpointName();
    }

    public override async Task HandleAsync(UserUpdateRequest request, CancellationToken cancellation)
    {
        var user = await db.Set<User>().SingleOrDefaultAsync(x => x.Id == request.Id, cancellation);
        if (user == null)
        {
            await HttpContext.Response.Failed(Message.CheckInput, [new ApiError(Message.NotFound(Message.UserId), request.Id)], cancellation);
            return;
        }

        user.Update(request.FirstName, request.LastName, request.Mobile);
        try { await db.SaveChangesAsync(cancellation); }
        catch (DbUpdateException exception)
        {
            logger.LogException(exception);
            var sqlException = exception.InnerException as SqlException;
            var duplicateMobile = sqlException?.Number == 2601 && sqlException.Message.Contains("IX_User_Mobile", StringComparison.Ordinal);
            if (duplicateMobile == false) throw;

            await HttpContext.Response.Failed(Message.CheckInput, [new ApiError(Message.Duplicate(Message.Mobile), request.Mobile)], cancellation);
            return;
        }
        await Send.Success(Message.Updated, cancellation);
    }
}
