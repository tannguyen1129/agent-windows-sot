using SOTExam.Agent.Service.Services;
using Xunit;

namespace SOTExam.Agent.Service.Tests;

public sealed class SignatureServiceTests
{
    [Fact]
    public void SignHandshake_IsDeterministicForSameInput()
    {
        var service = new SignatureService();

        var a = service.SignHandshake("secret", "token", "device-1", "nonce-1", 1700000000);
        var b = service.SignHandshake("secret", "token", "device-1", "nonce-1", 1700000000);

        Assert.Equal(a, b);
        Assert.Equal(64, a.Length);
    }

    [Fact]
    public void SignHandshake_ChangesWhenNonceChanges()
    {
        var service = new SignatureService();

        var a = service.SignHandshake("secret", "token", "device-1", "nonce-1", 1700000000);
        var b = service.SignHandshake("secret", "token", "device-1", "nonce-2", 1700000000);

        Assert.NotEqual(a, b);
    }
}
