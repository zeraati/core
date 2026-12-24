using App.Domain;

namespace App.Endpoint;

public class UserGetResponse(User user)
{
    public long Id { get; } = user.Id;
    public string FirstName { get;} = user.FirstName;
    public string LastName { get; } = user.LastName;
    public string Mobile { get;} = user.Mobile;
}
