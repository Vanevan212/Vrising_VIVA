using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using Microsoft.Win32;

namespace VivaLauncher;

public partial class MainWindow : Window
{
    private readonly ProfileStore profiles;
    private readonly string downloadFolder;
    private readonly GameRuntime runtime = new();
    private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(25) };
    private readonly Updates updates;
    private SteamGame? game;
    private ProfileUpdate? available;
    private CancellationTokenSource? operation;
    private bool checking;
    private bool playing;
    private string RuntimeParent => profiles.Settings.RuntimeParent ?? App.DefaultRuntimeParent;

    public MainWindow() : this(App.Home) { }

    internal MainWindow(string launcherHome)
    {
        profiles = new ProfileStore(launcherHome);
        downloadFolder = Path.Combine(launcherHome, "downloads");
        InitializeComponent();
        updates = new Updates(http);
    }

    private async void WindowLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            game = profiles.Settings.SteamFolder is { } path ? SteamGame.Inspect(path) : null;
            game ??= SteamGame.Discover();
        }
        catch (IOException) { game = null; }
        try { await runtime.RecoverLaunchAsync(RuntimeParent); }
        catch (Exception error) { Status.Text = error.Message; }
        Refresh();
        if (profiles.Active is null)
            await DownloadInitialProfileAsync();
        else
            await CheckUpdatesAsync(quiet: true);
    }

    private void Refresh()
    {
        var active = profiles.Active;
        ProfileVersion.Text = active is null ? "Nenhum perfil instalado" :
            $"Perfil {active.Manifest.Version} · WolfDashMechanic {active.Manifest.WolfDashVersion}";
        SteamPath.Text = game?.Folder ?? "V Rising não localizado";
        RuntimePath.Text = Path.Combine(RuntimeParent, "VRISING-VIVA-runtime");
        bool ready = operation is null && !playing;
        ImportButton.IsEnabled = ready;
        CheckButton.IsEnabled = ready && !checking;
        CheckButton.Content = active is null ? "Baixar perfil" : "Verificar atualizações";
        RollbackButton.IsEnabled = ready && profiles.Previous is not null;
        SteamButton.IsEnabled = ready;
        StorageButton.IsEnabled = ready;
        PlayButton.IsEnabled = ready && active is not null && game is not null;
        PlayButton.Content = playing ? "Jogo aberto" : "Jogar com mods";
        LogButton.IsEnabled = game is not null;
        Version? current = ProfileStore.ParseVersion(active?.Manifest.Version);
        if (available is { } release && current is not null && release.Version > current)
        {
            UpdateTitle.Text = $"Atualização {release.Version} disponível · {release.Bytes / 1_000_000d:0.0} MB";
            UpdateNotes.Text = release.Notes.Length > 1200 ? release.Notes[..1200] + "…" : release.Notes;
            UpdatePanel.Visibility = Visibility.Visible;
            UpdateButton.IsEnabled = ready;
        }
        else
            UpdatePanel.Visibility = Visibility.Collapsed;
    }

    private async void ImportClick(object sender, RoutedEventArgs e)
    {
        var picker = new OpenFileDialog { Title = "Importar perfil VRISING VIVA", Filter = "Perfil ZIP|*.zip" };
        if (picker.ShowDialog(this) != true)
            return;
        await RunAsync(async (progress, token) =>
        {
            runtime.RequireClosed();
            var profile = await profiles.ImportAsync(picker.FileName, progress, token);
            return $"Perfil {profile.Manifest.Version} instalado.";
        });
        await CheckUpdatesAsync(quiet: true);
    }

    private async void CheckClick(object sender, RoutedEventArgs e)
    {
        if (profiles.Active is null)
            await DownloadInitialProfileAsync();
        else
            await CheckUpdatesAsync(quiet: false);
    }

    private Task DownloadInitialProfileAsync() => RunAsync(async (progress, token) =>
    {
        progress.Report(new("Buscando o perfil VRISING VIVA no GitHub…"));
        ProfileUpdate? release;
        try
        {
            release = await updates.CheckAsync(installed: null, token);
        }
        catch (Exception error) when (!token.IsCancellationRequested &&
            (error is HttpRequestException or JsonException or OperationCanceledException))
        {
            return "O GitHub está indisponível. Clique em Baixar perfil para tentar novamente.";
        }
        if (release is null)
            return "Nenhum perfil publicado está disponível no GitHub. Use Baixar perfil para tentar novamente.";

        var profile = await InstallReleaseAsync(release, progress, token);
        return $"Perfil {profile.Manifest.Version} instalado. Clique em Jogar com mods para começar.";
    });

    private async Task CheckUpdatesAsync(bool quiet)
    {
        if (checking || ProfileStore.ParseVersion(profiles.Active?.Manifest.Version) is not { } version)
            return;
        checking = true;
        Refresh();
        try
        {
            using var token = new CancellationTokenSource(TimeSpan.FromSeconds(12));
            available = await updates.CheckAsync(version, token.Token);
            if (!quiet && operation is null)
                Status.Text = available is null ? "O perfil está atualizado." : $"Perfil {available.Version} disponível.";
        }
        catch (Exception error) when (error is HttpRequestException or JsonException or OperationCanceledException)
        {
            if (!quiet && operation is null)
                Status.Text = "O GitHub está indisponível. Você ainda pode importar um ZIP.";
        }
        finally
        {
            checking = false;
            Refresh();
        }
    }

    private async void UpdateClick(object sender, RoutedEventArgs e)
    {
        if (available is not { } update)
            return;
        await RunAsync(async (progress, token) =>
        {
            var profile = await InstallReleaseAsync(update, progress, token);
            return $"Perfil atualizado para {profile.Manifest.Version}.";
        });
    }

    private async Task<ProfileRevision> InstallReleaseAsync(ProfileUpdate release, IProgress<LauncherProgress> progress,
        CancellationToken token)
    {
        bool replacingProfile = profiles.Active is not null;
        if (replacingProfile)
            runtime.RequireClosed();
        string zip = await updates.DownloadAsync(release, downloadFolder, progress, token);
        try
        {
            if (replacingProfile)
                runtime.RequireClosed();
            return await profiles.ImportAsync(zip, progress, token, release.Version);
        }
        finally { File.Delete(zip); }
    }

    private async void RollbackClick(object sender, RoutedEventArgs e) =>
        await RunAsync((_, _) =>
        {
            runtime.RequireClosed();
            profiles.Rollback();
            return Task.FromResult($"Perfil {profiles.Active!.Manifest.Version} restaurado.");
        });

    private void SteamClick(object sender, RoutedEventArgs e)
    {
        var picker = new OpenFolderDialog { Title = "Pasta que contém VRising.exe" };
        if (picker.ShowDialog(this) != true)
            return;
        try
        {
            var chosen = SteamGame.Inspect(picker.FolderName);
            if (chosen is null)
                throw new IOException("Escolha a pasta do V Rising dentro de steamapps/common.");
            profiles.SaveLocations(chosen.Folder, profiles.Settings.RuntimeParent);
            game = chosen;
            Refresh();
        }
        catch (Exception error) { Status.Text = error.Message; }
    }

    private void StorageClick(object sender, RoutedEventArgs e)
    {
        var picker = new OpenFolderDialog { Title = "Onde guardar os mods e dados do perfil" };
        if (picker.ShowDialog(this) != true)
            return;
        try
        {
            if (game is not null)
            {
                // Validate the path without preparing a copy.
                var folder = Path.Combine(picker.FolderName, "VRISING-VIVA-runtime");
                if (Overlaps(folder, game.Folder))
                    throw new IOException("Escolha uma pasta fora da instalação da Steam.");
            }
            profiles.SaveLocations(profiles.Settings.SteamFolder, picker.FolderName);
            Refresh();
        }
        catch (Exception error) { Status.Text = error.Message; }
    }

    private async void PlayClick(object sender, RoutedEventArgs e)
    {
        if (game is not { } selected || profiles.Active is not { } profile)
            return;
        await RunAsync(async (progress, token) =>
        {
            runtime.RequireClosed();
            var source = SteamGame.Inspect(selected.Folder) ?? throw new IOException("A instalação da Steam não está disponível.");
            string parent = RuntimeParent;
            string folder = await runtime.PrepareAsync(source, parent, profile, progress, token);
            token.ThrowIfCancellationRequested();
            string log = Path.Combine(folder, "BepInEx", "LogOutput.log");
            DateTime previousWrite = File.GetLastWriteTimeUtc(log);
            var process = runtime.Launch(source, folder);
            playing = true;
            _ = WatchGameAsync(process, parent, log, previousWrite);
            return "V Rising iniciado. Aguardando o Progenitor carregar…";
        });
    }

    private async Task WatchGameAsync(Process process, string parent, string log, DateTime previousWrite)
    {
        try
        {
            using (process)
            {
                var startup = Stopwatch.StartNew();
                bool initialized = false;
                while (!process.HasExited && startup.Elapsed < TimeSpan.FromSeconds(90))
                {
                    await Task.Delay(TimeSpan.FromSeconds(2));
                    if (!HasClientStartup(log, previousWrite))
                        continue;
                    initialized = true;
                    Status.Text = "Progenitor e BepInEx carregados. Você pode entrar no servidor.";
                    break;
                }
                if (!process.HasExited && !initialized)
                    Status.Text = "O Progenitor ainda não confirmou a inicialização. Confira o log do jogo.";
                await process.WaitForExitAsync();
            }
            await runtime.RecoverLaunchAsync(parent);
        }
        catch (Exception error) { Status.Text = error.Message; }
        finally
        {
            playing = false;
            Refresh();
        }
    }

    private static bool HasClientStartup(string log, DateTime previousWrite)
    {
        if (File.GetLastWriteTimeUtc(log) <= previousWrite)
            return false;
        try
        {
            using var reader = new StreamReader(File.Open(log, FileMode.Open, FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete));
            bool progenitor = false;
            while (reader.ReadLine() is { } line)
            {
                progenitor |= line.Contains(":Progenitor] Progenitor ", StringComparison.Ordinal) &&
                    line.EndsWith(" loaded in client process.", StringComparison.Ordinal);
                if (line.Contains("Chainloader startup complete", StringComparison.Ordinal))
                    return progenitor;
            }
        }
        catch (IOException) { }
        return false;
    }

    private async Task RunAsync(Func<IProgress<LauncherProgress>, CancellationToken, Task<string>> action)
    {
        if (operation is not null)
            return;
        using var cancellation = new CancellationTokenSource();
        operation = cancellation;
        Progress.Visibility = Visibility.Visible;
        Progress.IsIndeterminate = true;
        CancelButton.Visibility = Visibility.Visible;
        Refresh();
        var progress = new Progress<LauncherProgress>(value =>
        {
            if (operation != cancellation)
                return;
            Status.Text = value.Message;
            Progress.IsIndeterminate = value.Fraction is null;
            Progress.Value = value.Fraction ?? 0;
        });
        try { Status.Text = await action(progress, cancellation.Token); }
        catch (OperationCanceledException) { Status.Text = "Operação cancelada."; }
        catch (Exception error) { Status.Text = error.Message; }
        finally
        {
            operation = null;
            Progress.Visibility = Visibility.Collapsed;
            CancelButton.Visibility = Visibility.Collapsed;
            Refresh();
        }
    }

    private void LogClick(object sender, RoutedEventArgs e)
    {
        try
        {
            string? log = game is null ? null : runtime.LogPath(game, RuntimeParent);
            if (log is null) { Status.Text = "O jogo ainda não gerou um log neste perfil."; return; }
            Process.Start(new ProcessStartInfo(log) { UseShellExecute = true });
        }
        catch (Exception error) { Status.Text = error.Message; }
    }

    private void CopyAddress(object sender, RoutedEventArgs e)
    {
        try { Clipboard.SetText("190.115.198.5:9915"); Status.Text = "Endereço copiado."; }
        catch (Exception error) { Status.Text = error.Message; }
    }

    private void CancelClick(object sender, RoutedEventArgs e) => operation?.Cancel();

    private void WindowClosing(object? sender, CancelEventArgs e)
    {
        if (playing)
        {
            e.Cancel = true;
            Status.Text = "Feche o V Rising para encerrar o launcher.";
            return;
        }
        if (operation is null)
            return;
        e.Cancel = true;
        operation.Cancel();
        Status.Text = "Cancelando. Aguarde a operação parar.";
    }

    private static bool Overlaps(string first, string second)
    {
        static bool Includes(string parent, string child)
        {
            string relative = Path.GetRelativePath(parent, child);
            return relative == "." || (!Path.IsPathRooted(relative) && relative != ".." &&
                !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal));
        }
        return Includes(first, second) || Includes(second, first);
    }
}
