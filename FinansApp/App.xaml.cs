using System.Windows;
using FinansApp.Data;

namespace FinansApp;

public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        await DatabaseBootstrapper.InitializeAsync();
    }
}
