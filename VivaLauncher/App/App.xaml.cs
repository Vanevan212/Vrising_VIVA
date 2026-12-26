using System.Diagnostics;
using System.IO;
using System.Windows;

namespace VivaLauncher;

public partial class App : Application
{
    private Mutex? instance;
    internal static string DefaultRuntimeParent => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VRISING VIVA");
    internal static string Home => Path.Combine(DefaultRuntimeParent, "Launcher");
    internal static string InstalledExe => Path.Combine(Home, "VRISING-VIVA.exe");
    private const string LauncherMutex = @"Local\VRISING-VIVA-Launcher";

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        bool installed = string.Equals(Environment.ProcessPath, InstalledExe, StringComparison.OrdinalIgnoreCase);
        instance = new Mutex(true, installed ? LauncherMutex : LauncherMutex + "-Setup", out bool first);
        if (!first)
        {
            MessageBox.Show("O VRISING VIVA já está aberto.", "VRISING VIVA");
            Shutdown();
            return;
        }
        try
        {
            if (installed && e.Args is ["--uninstall"])
            {
                var answer = MessageBox.Show(
                    "Remover o VRISING VIVA, os perfis, os mods e os dados locais criados pelo launcher, incluindo saves locais do perfil?",
                    "Desinstalar VRISING VIVA", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);
                if (answer == MessageBoxResult.Yes)
                    Uninstaller.Remove();
                Shutdown();
                return;
            }
            MainWindow = installed ? new MainWindow() : new SetupWindow();
            MainWindow.Show();
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "VRISING VIVA", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    internal static void Install()
    {
        if (Mutex.TryOpenExisting(LauncherMutex, out var running))
        {
            running.Dispose();
            throw new InvalidOperationException("Feche o launcher VRISING VIVA antes de atualizar o instalador.");
        }
        string source = Environment.ProcessPath ?? throw new IOException("Arquivo do instalador indisponível.");
        Directory.CreateDirectory(Home);
        string staging = InstalledExe + ".novo";
        try
        {
            File.Copy(source, staging, overwrite: true);
            File.Move(staging, InstalledExe, overwrite: true);
        }
        finally { File.Delete(staging); }

        string programs = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
        string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        Type shellType = Type.GetTypeFromProgID("WScript.Shell") ?? throw new IOException("Menu Iniciar indisponível.");
        dynamic shell = Activator.CreateInstance(shellType)!;
        CreateShortcut(shell, programs);
        if (!string.IsNullOrEmpty(desktop))
            CreateShortcut(shell, desktop);
        Uninstaller.Register();
    }

    private static void CreateShortcut(dynamic shell, string directory)
    {
        dynamic shortcut = shell.CreateShortcut(Path.Combine(directory, "VRISING VIVA.lnk"));
        shortcut.TargetPath = InstalledExe;
        shortcut.WorkingDirectory = Home;
        shortcut.Description = "Launcher VRISING VIVA";
        shortcut.IconLocation = InstalledExe + ",0";
        shortcut.Save();
    }

    internal static void OpenInstalled() => Process.Start(new ProcessStartInfo(InstalledExe)
    {
        WorkingDirectory = Home,
        UseShellExecute = true
    });

    protected override void OnExit(ExitEventArgs e)
    {
        instance?.Dispose();
        base.OnExit(e);
    }
}
