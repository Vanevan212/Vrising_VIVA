using System.Windows;

namespace VivaLauncher;

public partial class SetupWindow : Window
{
    public SetupWindow() => InitializeComponent();

    private void CloseClick(object sender, RoutedEventArgs e) => Close();

    private async void InstallClick(object sender, RoutedEventArgs e)
    {
        InstallButton.IsEnabled = false;
        Status.Text = "Instalando…";
        try
        {
            await Task.Run(App.Install);
            App.OpenInstalled();
            Close();
        }
        catch (Exception error)
        {
            Status.Text = error.Message;
            InstallButton.IsEnabled = true;
        }
    }
}
