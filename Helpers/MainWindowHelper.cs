using System;
using System.Threading.Tasks;
using ArchipelaGalaxy.Views;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;

namespace ArchipelaGalaxy.Helpers;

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
                try
                {
                    Dispatcher.UIThread.Invoke(main.ConnectDolphin);
                }
                catch (TaskCanceledException)
                {
                    
                }
            }
        }
    }

    public static void DisconnectDolphin ()
    {
        if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.MainWindow is MainWindow main)
            {
                try {
                    Dispatcher.UIThread.Invoke(main.DisconnectDolphin);
                }
                catch (TaskCanceledException)
                {
                    
                }
            }
        }
    }

    public static void ConnectRiivolution ()
    {
        if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.MainWindow is MainWindow main)
            {
                try {
                    Dispatcher.UIThread.Invoke(main.ConnectRiivolution);
                }
                catch (TaskCanceledException)
                {
                    
                }
            }
        }
    }

    public static void DisconnectRiivolution ()
    {
        if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.MainWindow is MainWindow main)
            {
                try {
                    Dispatcher.UIThread.Invoke(main.DisconnectRiivolution);
                }
                catch (TaskCanceledException)
                {
                    
                }
            }
        }
    }

    public static void ConnectArchipelago ()
    {
        if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.MainWindow is MainWindow main)
            {
                try {
                    Dispatcher.UIThread.Invoke(main.ConnectArchipelago);
                }
                catch (TaskCanceledException)
                {
                    
                }
            }
        }
    }

    public static void DisconnectArchipelago ()
    {
        if (Application.Current!.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.MainWindow is MainWindow main)
            {
                try {
                    Dispatcher.UIThread.Invoke(main.DisconnectArchipelago);
                }
                catch (TaskCanceledException)
                {
                    
                }
            }
        }
    }
}