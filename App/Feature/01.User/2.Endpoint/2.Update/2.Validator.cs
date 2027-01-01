using App.Domain;
using Common.Extension;
using System.Text.RegularExpressions;

namespace App.Endpoint;

public class UserUpdateValidator : IPreProcessor<UserUpdateRequest>
{
    public async Task PreProcessAsync(IPreProcessorContext<UserUpdateRequest> context, CancellationToken cancellation)
    {
        var request = context.Request!;
        var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
        List<ApiError> errors = [];

        var exists = await db.Set<User>().AnyAsync(x => x.Id == request.Id, cancellation);
        if (exists == false) errors.Add(new ApiError(Message.NotFound(Message.UserId), request.Id));
        if (request.FirstName.Empty()) errors.Add(new ApiError(Message.Required(Message.FirstName), request.FirstName));
        if (request.LastName.Empty()) errors.Add(new ApiError(Message.Required(Message.LastName), request.LastName));
        if (request.Mobile.Empty()) errors.Add(new ApiError(Message.Required(Message.Mobile), request.Mobile));
        else
        {
            var validMobile = Regex.IsMatch(request.Mobile, @"\A09[0-9]{9}\z");
            if (validMobile == false) errors.Add(new ApiError(Message.InvalidMobileFormat));
            else
            {
                var mobileExists = await db.Set<User>().AnyAsync(x => x.Mobile == request.Mobile && x.Id != request.Id, cancellation);
                if (mobileExists) errors.Add(new ApiError(Message.Duplicate(Message.Mobile), request.Mobile));
            }
        }

        if (errors.Count > 0) await context.HttpContext.Response.Failed(Message.CheckInput, errors, cancellation);
    }
}
