using System;
using ArchipelaGalaxy.Views;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;

class MainWindowHelper
{
    public static void SetPort (int port)
    {
        if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.MainWindow is MainWindow main)
            {
                Dispatcher.UIThread.Invoke(() =>
                {
                    main.SetPort(port);
                });
            }
        }
    }

    public static void ConnectDolphin ()
    {
        if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.MainWindow is MainWindow main)
            {
                Dispatcher.UIThread.Invoke(main.ConnectDolphin);
            }
        }
    }

    public static void DisconnectDolphin ()
    {
        if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.MainWindow is MainWindow main)
            {
                Dispatcher.UIThread.Invoke(main.DisconnectDolphin);
            }
        }
    }

    public static void ConnectRiivolution ()
    {
        if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.MainWindow is MainWindow main)
            {
                Dispatcher.UIThread.Invoke(main.ConnectRiivolution);
            }
        }
    }

    public static void DisconnectRiivolution ()
    {
        if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.MainWindow is MainWindow main)
            {
                Dispatcher.UIThread.Invoke(main.DisconnectRiivolution);
            }
        }
    }
}