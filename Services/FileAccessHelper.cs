namespace MyMauiApp.Services;

public static class FileAccessHelper
{
    public static string GetLocalFilesPath(string filename) =>
         Path.Combine(FileSystem.AppDataDirectory, filename);
}