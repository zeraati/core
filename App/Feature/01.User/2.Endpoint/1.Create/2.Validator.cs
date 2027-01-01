using App.Domain;
using Common.Extension;
using System.Text.RegularExpressions;

namespace App.Endpoint;

sealed class UserCreateValidator : IPreProcessor<UserCreateRequest>
{
    public async Task PreProcessAsync(IPreProcessorContext<UserCreateRequest> context, CancellationToken cancellation)
    {
        var request = context.Request!;
        List<ApiError> errors = [];

        if (request.FirstName.Empty())
            errors.Add(new ApiError(Message.Required(Message.FirstName), request.FirstName));

        if (request.LastName.Empty())
            errors.Add(new ApiError(Message.Required(Message.LastName), request.LastName));

        if (request.Password.Empty())
            errors.Add(new ApiError(Message.Required(Message.Password)));

        if (request.Mobile.Empty())
            errors.Add(new ApiError(Message.Required(Message.Mobile), request.Mobile));
        else
        {
            var validMobile = Regex.IsMatch(request.Mobile, @"\A09[0-9]{9}\z");
            if (validMobile == false)
                errors.Add(new ApiError(Message.InvalidMobileFormat));
            else
            {
                var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var mobileExists = await db.Set<User>().AnyAsync(x => x.Mobile == request.Mobile, cancellation);
                if (mobileExists)
                    errors.Add(new ApiError(Message.Duplicate(Message.Mobile), request.Mobile));
            }
        }

        if (errors.Count > 0)
            await context.HttpContext.Response.Failed(Message.CheckInput, errors, cancellation);
    }
}
