using App.Domain;
using Common.Broker;
using Microsoft.Data.SqlClient;

namespace App.Endpoint;

public class UserCreate(AppDbContext db, BrokerService brokerService, ILogger<UserCreate> logger) : FastEndpoint<UserCreateRequest, long>
{
    public override void Configure()
    {
        Post("user");
        PreProcessor<UserCreateValidator>();
        PermissionsByEndpointName();
        //AllowAnonymous();
    }

    public override async Task HandleAsync(UserCreateRequest command, CancellationToken cancellation)
    {
        var user = new User(command.FirstName, command.LastName, command.Mobile, command.Password);
        var saved = await SaveUser(user, command.Mobile, cancellation);
        if (saved == false) return;

        //await brokerService.Publish(nameof(UserCreate),user, HttpContext, cancellation);
        await Send.Success(user.Id, Message.Created, cancellation);
    }

    private async Task<bool> SaveUser(User user, string mobile, CancellationToken cancellation)
    {
        db.Set<User>().Add(user);
        try { await db.SaveChangesAsync(cancellation); }
        catch (DbUpdateException exception)
        {
            logger.LogException(exception);
            var sqlException = exception.InnerException as SqlException;
            var duplicateMobile = sqlException?.Number == 2601 && sqlException.Message.Contains("IX_User_Mobile", StringComparison.Ordinal);
            if (duplicateMobile == false) throw;

            await HttpContext.Response.Failed(Message.CheckInput, [new ApiError(Message.Duplicate(Message.Mobile), mobile)], cancellation);
            return false;
        }

        return true;
    }
}
