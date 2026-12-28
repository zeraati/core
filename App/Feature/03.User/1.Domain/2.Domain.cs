using System.Text;
using System.Security.Cryptography;

namespace App.Domain;

public partial class User
{
    public User(string firstName, string lastName, string mobile, string password)
    {
        FirstName = firstName;
        LastName = lastName;
        Mobile = mobile;

        PasswordHash = HashPassword(password);
    }

    public void ChangePassword(string password) => PasswordHash = HashPassword(password);

    public void Update(string firstName, string lastName, string mobile)
    {
        FirstName = firstName;
        LastName = lastName;
        Mobile = mobile;
    }

    public bool VerifyPassword(string password)=> CryptographicOperations.FixedTimeEquals(HashPassword(password), PasswordHash);

    private static byte[] HashPassword(string password)
    {
        return Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password), Array.Empty<byte>(),
            iterations:600_000, HashAlgorithmName.SHA256, outputLength:32);
    }
}
