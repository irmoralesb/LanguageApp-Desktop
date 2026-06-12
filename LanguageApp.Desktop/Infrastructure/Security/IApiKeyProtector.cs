namespace LanguageApp.Desktop.Infrastructure.Security;

public interface IApiKeyProtector
{
    byte[] Protect(string plainText);
    string Unprotect(byte[] protectedData);
}
