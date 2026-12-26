using System.Text.Json;

namespace VivaLauncher;

internal static class LocalFiles
{
    internal static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    internal static T? Read<T>(string path) =>
        File.Exists(path) ? JsonSerializer.Deserialize<T>(File.ReadAllText(path), Json) : default;

    internal static void Write<T>(string path, T value)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, value, Json);
                stream.Flush(flushToDisk: true);
            }
            File.Move(temporary, path, overwrite: true);
        }
        finally { File.Delete(temporary); }
    }

    internal static bool Inside(string parent, string path)
    {
        string root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(parent));
        string candidate = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
        return candidate.Equals(root, StringComparison.OrdinalIgnoreCase) ||
            candidate.StartsWith(Path.EndsInDirectorySeparator(root) ? root : root + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase);
    }

    internal static void RejectLinkedPath(string path)
    {
        for (var directory = new DirectoryInfo(Path.GetFullPath(path)); directory is not null; directory = directory.Parent)
            if (directory.Exists && (directory.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new IOException($"A pasta {directory.FullName} é um link. Escolha uma pasta local comum.");
    }

    internal static void DeleteDirectory(string parent, string path)
    {
        if (!Directory.Exists(path))
            return;
        if (!Inside(parent, path) || Path.GetRelativePath(parent, path) == ".")
            throw new IOException("O diretório não pertence ao launcher.");
        RejectLinkedPath(path);
        Directory.Delete(path, recursive: true);
    }

    internal static void EnsureSpace(string path, long bytes, Func<string, long>? measure = null)
    {
        long available = measure?.Invoke(path) ?? new DriveInfo(Path.GetPathRoot(Path.GetFullPath(path))!).AvailableFreeSpace;
        if (available < bytes)
            throw new IOException($"Espaço insuficiente. Necessário: {Size(bytes)}. Disponível: {Size(available)}.");
    }

    public static string Size(long bytes) => bytes >= 1_000_000_000
        ? $"{bytes / 1_000_000_000d:0.0} GB" : $"{bytes / 1_000_000d:0.0} MB";

    internal static IEnumerable<FileInfo> Files(string root) =>
        new DirectoryInfo(root).EnumerateFiles("*", new EnumerationOptions
        {
            RecurseSubdirectories = true,
            AttributesToSkip = FileAttributes.ReparsePoint
        });

    internal static async Task CopyAsync(string source, string target, CancellationToken token)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        await using var input = new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read, 256 * 1024, true);
        await using var output = new FileStream(target, FileMode.Create, FileAccess.Write, FileShare.None, 256 * 1024, true);
        await input.CopyToAsync(output, 256 * 1024, token);
    }

    internal static async Task CopyTreeAsync(string source, string target, CancellationToken token)
    {
        if (!Directory.Exists(source))
            return;
        RejectLinkedPath(source);
        RejectLinkedPath(target);
        foreach (var file in Files(source))
        {
            token.ThrowIfCancellationRequested();
            string destination = Path.Combine(target, Path.GetRelativePath(source, file.FullName));
            RejectLinkedPath(Path.GetDirectoryName(destination)!);
            if (File.Exists(destination) && (File.GetAttributes(destination) & FileAttributes.ReparsePoint) != 0)
                throw new IOException($"O arquivo {destination} é um link.");
            await CopyAsync(file.FullName, destination, token);
        }
    }
}

public sealed record LauncherProgress(string Message, double? Fraction = null);
