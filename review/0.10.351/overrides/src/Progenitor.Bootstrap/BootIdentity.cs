using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace Progenitor.Bootstrap;

/// <summary>
/// AUTOUPDATE5: the running Bootstrap's identity (its file, sha256 and version), captured at the start of <c>Load</c>
/// before any promote can rename the file, and the start-loop guard (<see cref="Progenitor.SelfUpdate.BootHealth"/>) run
/// right after. Core and the Dev bridge read these by reflection (Core does not reference Bootstrap): the bridge's
/// <c>ping</c> lists the image as <c>Bootstrap</c>, Core's self-update compares it with a release.
/// </summary>
public static class BootIdentity
{
    /// <summary>The sha256 of the Bootstrap image this process runs (lower-case hex), or empty when it could not be read.</summary>
    public static string Sha256 { get; private set; } = "";

    /// <summary>The running Bootstrap's file.</summary>
    public static string Path { get; private set; } = "";

    public static string Version => MyPluginInfo.PLUGIN_VERSION;


    internal static void Capture()
    {
        try
        {
            Path = Assembly.GetExecutingAssembly().Location ?? "";
            if (Path.Length == 0 || !File.Exists(Path)) return;
            using var sha = SHA256.Create();
            using var s = new FileStream(Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var h = sha.ComputeHash(s);
            var sb = new StringBuilder(h.Length * 2);
            foreach (byte b in h) sb.Append(b.ToString("x2"));
            Sha256 = sb.ToString();
        }
        catch (Exception e)
        {
            ProcessHost.Log?.LogWarning("Bootstrap: could not hash its own image: " + e.Message);
        }
    }

}