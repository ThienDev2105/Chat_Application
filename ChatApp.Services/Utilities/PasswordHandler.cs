using System;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

public class PasswordHashHandler
{
    private const int SaltSize = 128 / 8;      // 16 bytes
    private const int SubkeySize = 256 / 8;    // 32 bytes
    private const int IterationCount = 10000;

    public static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);

        var subkey = KeyDerivation.Pbkdf2(
            password,
            salt,
            KeyDerivationPrf.HMACSHA256,
            IterationCount,
            SubkeySize
        );

        // Format:
        // [0]      = version
        // [1..4]   = PRF
        // [5..8]   = iteration count
        // [9..12]  = salt length
        // [13..]   = salt + subkey
        var outputBytes = new byte[13 + salt.Length + subkey.Length];

        outputBytes[0] = 0x01;
        WriteNetworkByteOrder(outputBytes, 1, (uint)KeyDerivationPrf.HMACSHA256);
        WriteNetworkByteOrder(outputBytes, 5, (uint)IterationCount);
        WriteNetworkByteOrder(outputBytes, 9, (uint)salt.Length);

        Buffer.BlockCopy(salt, 0, outputBytes, 13, salt.Length);
        Buffer.BlockCopy(subkey, 0, outputBytes, 13 + salt.Length, subkey.Length);

        return Convert.ToBase64String(outputBytes);
    }

    public static bool VerifyPassword(string password, string hashedPassword)
    {
        var decoded = Convert.FromBase64String(hashedPassword);

        if (decoded[0] != 0x01)
            return false;

        var prf = (KeyDerivationPrf)ReadNetworkByteOrder(decoded, 1);
        var iterationCount = (int)ReadNetworkByteOrder(decoded, 5);
        var saltLength = (int)ReadNetworkByteOrder(decoded, 9);

        var salt = new byte[saltLength];
        Buffer.BlockCopy(decoded, 13, salt, 0, saltLength);

        var storedSubkey = new byte[decoded.Length - 13 - saltLength];
        Buffer.BlockCopy(decoded, 13 + saltLength, storedSubkey, 0, storedSubkey.Length);

        var generatedSubkey = KeyDerivation.Pbkdf2(
            password,
            salt,
            prf,
            iterationCount,
            storedSubkey.Length
        );

        return CryptographicOperations.FixedTimeEquals(storedSubkey, generatedSubkey);
    }

    private static void WriteNetworkByteOrder(byte[] buffer, int offset, uint value)
    {
        buffer[offset + 0] = (byte)(value >> 24);
        buffer[offset + 1] = (byte)(value >> 16);
        buffer[offset + 2] = (byte)(value >> 8);
        buffer[offset + 3] = (byte)(value);
    }

    private static uint ReadNetworkByteOrder(byte[] buffer, int offset)
    {
        return ((uint)buffer[offset + 0] << 24)
             | ((uint)buffer[offset + 1] << 16)
             | ((uint)buffer[offset + 2] << 8)
             | buffer[offset + 3];
    }
}
