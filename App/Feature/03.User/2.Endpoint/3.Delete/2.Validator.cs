using App.Domain;

namespace App.Endpoint;

public class UserDeleteValidator : IPreProcessor<UserDeleteRequest>
{
    public async Task PreProcessAsync(IPreProcessorContext<UserDeleteRequest> context, CancellationToken cancellation)
    {
        var request = context.Request!;
        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        var exists = await db.Set<User>().AnyAsync(x => x.Id == request.Id, cancellation);
        if (exists == false) await context.HttpContext.Response.Failed(Message.CheckInput, [new ApiError(Message.NotFound(Message.UserId), request.Id)], cancellation);
    }
}
