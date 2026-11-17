using System.Security.Cryptography;
using System.Text;

namespace PromotionsManager.ConsoleApp;

/// <summary>PBKDF2 (HMAC-SHA512, 210000 ітерацій, 32 байти); сіль — Guid. Так само захешовані паролі в SQL-скрипті.</summary>
public static class PasswordHasher
{
    private const int Iterations = 210_000;
    private const int HashSize = 32;

    public static byte[] Hash(string password, Guid salt) =>
        Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt.ToByteArray(),
            Iterations,
            HashAlgorithmName.SHA512,
            HashSize);

    public static bool Verify(string password, byte[] expectedHash, Guid salt) =>
        CryptographicOperations.FixedTimeEquals(Hash(password, salt), expectedHash);
}
