using System.Threading.Tasks;
using ArchipelaGalaxy.Views;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;

namespace ArchipelaGalaxy.Helpers;

class ErrorWindowHelper
{
    public static async Task ShowError (string title, string message, bool blocking = false)
    {
        if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            await Dispatcher.UIThread.Invoke(async () =>
            {
                var errorWindow = new ErrorWindow(title, message);
                if (blocking && desktop.MainWindow is not null)
                {
                    await errorWindow.ShowDialog(desktop.MainWindow);
                }
                else
                {
                    errorWindow.Show();
                }
            });
        }
    }
}