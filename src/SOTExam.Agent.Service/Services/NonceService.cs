using System.Security.Cryptography;

namespace SOTExam.Agent.Service.Services;

public sealed class NonceService
{
    public string GenerateNonce()
    {
        Span<byte> bytes = stackalloc byte[16];
        RandomNumberGenerator.Fill(bytes);
        return Convert.ToHexString(bytes);
    }
}
