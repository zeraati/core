using App.Domain;
using Common.Extension;

namespace App.Endpoint;

public class UserSetPasswordValidator : IPreProcessor<UserSetPasswordRequest>
{
    public async Task PreProcessAsync(IPreProcessorContext<UserSetPasswordRequest> context, CancellationToken cancellation)
    {
        List<ApiError> errors = [];

        var request = context.Request!;
        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        var exists = await db.Set<User>().AnyAsync(x => x.Id == request.Id, cancellation);
        if (exists == false) errors.Add(new ApiError(Message.NotFound(Message.UserId), request.Id));

        var passwordEmpty = request.Password.Empty();
        if (passwordEmpty) errors.Add(new ApiError(Message.Required(Message.Password)));

        if (errors.Count > 0) await context.HttpContext.Response.Failed(Message.CheckInput, errors, cancellation);
    }
}
