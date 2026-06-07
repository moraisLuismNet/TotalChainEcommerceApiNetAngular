using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Domain.Models;

namespace TotalChainEcommerceApiNet.Infrastructure.Auth;

public class HashService : IHashService
{
    public HashResult Hash(string plainText)
    {
        var salt = new byte[16];
        using (var random = RandomNumberGenerator.Create()) random.GetBytes(salt);
        return Hash(plainText, salt);
    }

    public HashResult Hash(string plainText, byte[] salt)
    {
        var derivedKey = KeyDerivation.Pbkdf2(password: plainText, salt: salt, prf: KeyDerivationPrf.HMACSHA1, iterationCount: 10000, numBytesRequested: 32);
        return new HashResult { Hash = Convert.ToBase64String(derivedKey), Salt = salt };
    }
}
