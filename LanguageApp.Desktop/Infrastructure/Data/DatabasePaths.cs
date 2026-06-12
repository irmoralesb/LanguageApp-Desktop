using System.IO;

namespace LanguageApp.Desktop.Infrastructure.Data;

public static class DatabasePaths
{
    public static string GetDatabasePath()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LanguageApp");
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, "languageapp.db");
    }
}
