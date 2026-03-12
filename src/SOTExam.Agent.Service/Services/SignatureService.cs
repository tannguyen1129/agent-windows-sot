using System.Security.Cryptography;
using System.Text;

namespace SOTExam.Agent.Service.Services;

public sealed class SignatureService
{
    public string SignHandshake(string sharedSecret, string joinIntentToken, string deviceId, string nonce, long timestampUnix)
    {
        var payload = $"{joinIntentToken}.{deviceId}.{nonce}.{timestampUnix}";
        var key = Encoding.UTF8.GetBytes(sharedSecret);
        var data = Encoding.UTF8.GetBytes(payload);
        using var hmac = new HMACSHA256(key);
        var hash = hmac.ComputeHash(data);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
