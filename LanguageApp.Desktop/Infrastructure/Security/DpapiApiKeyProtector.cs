using System.Security.Cryptography;
using System.Text;

namespace LanguageApp.Desktop.Infrastructure.Security;

public sealed class DpapiApiKeyProtector : IApiKeyProtector
{
    public byte[] Protect(string plainText)
    {
        var bytes = Encoding.UTF8.GetBytes(plainText);
        return ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
    }

    public string Unprotect(byte[] protectedData)
    {
        var bytes = ProtectedData.Unprotect(protectedData, null, DataProtectionScope.CurrentUser);
        return Encoding.UTF8.GetString(bytes);
    }
}
