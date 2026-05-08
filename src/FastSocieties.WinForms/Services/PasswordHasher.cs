using System.Security.Cryptography;
using System.Text;

namespace FastSocieties.WinForms.Services;

public static class PasswordHasher
{
    public static string Hash(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password.Trim()));
        return Convert.ToHexString(bytes);
    }

    public static bool Verify(string password, string expectedHash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(expectedHash))
        {
            return false;
        }

        var suppliedHash = Hash(password);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(suppliedHash),
            Encoding.UTF8.GetBytes(expectedHash));
    }
}
