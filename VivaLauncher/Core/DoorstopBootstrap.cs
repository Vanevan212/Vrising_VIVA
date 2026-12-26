using System.Security.Cryptography;

namespace VivaLauncher;

internal static class DoorstopBootstrap
{
    private const string Loader = "winhttp.dll";
    private const string Journal = "doorstop-session.json";

    internal static void Prepare(SteamGame game, string profile, string workspace)
    {
        LocalFiles.RejectLinkedPath(game.Folder);
        LocalFiles.RejectLinkedPath(profile);
        Recover(workspace);

        string source = Path.Combine(profile, Loader);
        string destination = Path.Combine(game.Folder, Loader);
        string hash = Hash(source);
        if (File.Exists(destination))
        {
            if (Hash(destination) != hash)
                throw new IOException("A pasta do V Rising já tem um winhttp.dll diferente do usado pelo perfil VRISING VIVA.");
            return;
        }

        string id = Guid.NewGuid().ToString("N");
        string stage = Stage(game.Folder, id);
        string journal = Path.Combine(workspace, Journal);
        try
        {
            File.Copy(source, stage);
            LocalFiles.Write(journal, new Session(game.Folder, id, hash));
            File.Move(stage, destination);
        }
        catch
        {
            File.Delete(journal);
            File.Delete(stage);
            throw;
        }
    }

    internal static void Recover(string workspace)
    {
        LocalFiles.RejectLinkedPath(workspace);
        string journal = Path.Combine(workspace, Journal);
        var session = LocalFiles.Read<Session>(journal);
        if (session is null)
            return;
        if (!Guid.TryParseExact(session.Id, "N", out _))
            throw new IOException("O registro de inicialização do VRISING VIVA está inválido.");

        if (SteamGame.Inspect(session.GameFolder) is null)
        {
            File.Delete(journal);
            return;
        }
        LocalFiles.RejectLinkedPath(session.GameFolder);
        string stage = Stage(session.GameFolder, session.Id);
        string destination = Path.Combine(session.GameFolder, Loader);
        if (File.Exists(stage))
            File.Delete(stage);
        else if (File.Exists(destination) &&
                 (File.GetAttributes(destination) & FileAttributes.ReparsePoint) == 0 && Hash(destination) == session.Hash)
            File.Delete(destination);

        File.Delete(journal);
    }

    private static string Stage(string folder, string id) => Path.Combine(folder, $".viva-doorstop-{id}.tmp");

    private static string Hash(string path)
    {
        using var stream = File.OpenRead(path);
        return Convert.ToHexString(SHA256.HashData(stream));
    }

    private sealed record Session(string GameFolder, string Id, string Hash);
}
