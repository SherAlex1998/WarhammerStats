using System.Buffers.Text;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Caching.Memory;

namespace WarhammerStats.Api.Auth;

public sealed class SignInStateStore : ISecureDataFormat<AuthenticationProperties>
{
    private const int KeySize = 32;
    private const int MaxSignIns = 10_000;

    private readonly MemoryCache _signIns = new(new MemoryCacheOptions { SizeLimit = MaxSignIns });
    private readonly TimeSpan _lifetime;

    public SignInStateStore(TimeSpan lifetime)
    {
        _lifetime = lifetime;
    }

    public string Protect(AuthenticationProperties data)
    {
        var key = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(KeySize));
        _signIns.Set(key, data, new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = _lifetime, Size = 1 });
        return key;
    }

    public string Protect(AuthenticationProperties data, string? purpose)
    {
        return Protect(data);
    }

    public AuthenticationProperties? Unprotect(string? protectedText)
    {
        if (protectedText is null) return null;

        var data = _signIns.Get<AuthenticationProperties>(protectedText);
        _signIns.Remove(protectedText);
        return data;
    }

    public AuthenticationProperties? Unprotect(string? protectedText, string? purpose)
    {
        return Unprotect(protectedText);
    }
}
