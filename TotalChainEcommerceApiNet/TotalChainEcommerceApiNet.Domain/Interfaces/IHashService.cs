using TotalChainEcommerceApiNet.Domain.Models;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface IHashService
{
    HashResult Hash(string plainText);
    HashResult Hash(string plainText, byte[] salt);
}
