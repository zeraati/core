namespace App.Endpoint;

public record UserUpdateRequest(long Id, string FirstName, string LastName, string Mobile);
