using System;
using ArchipelaGalaxy.ViewModels;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Threading.Tasks;
using ArchipelaGalaxy.Helpers;
using Avalonia.Platform.Storage;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Microsoft.VisualBasic;
using Hack.io.Utility;
using ArchipelaGalaxy.Network;
using Avalonia.Media;

namespace ArchipelaGalaxy.Views
{

    public partial class MainWindow : Window
    {

        public MainWindowViewModel ViewModel
        {
            get => (MainWindowViewModel)DataContext!;
            set => DataContext = value;
        }

        public MainWindow()
        {
            InitializeComponent();
            ViewModel = new MainWindowViewModel();
        }

        private void OpenDolphinPrompt()
        {
            Console.WriteLine("Opening DolphinPrompt");
            var dolphinPrompt = new DolphinPrompt();
            dolphinPrompt.Show();
        }

        public void OpenDolphin(object? sender, RoutedEventArgs args)
        {
            if (DolphinHelper.DolphinPath is null)
            {
                OpenDolphinPrompt();
            }
            else
            {
                DolphinHelper.LaunchMod();
            }
        }

        public void OpenIsoWindow(object? sender, RoutedEventArgs args)
        {
            Console.WriteLine("Opening IsoWindow");
            var isoWindow = new IsoWindow();
            isoWindow.Show();
            //desktop.MainWindow = isoWindow;
            /*isoWindow.Closed += (_, _) =>
            {
                if (Builder.IsGeneratedMod())
                {
                    desktop.MainWindow = new MainWindow();
                    desktop.MainWindow.Show();
                }
            };*/
        }

        public async void OpenPatch(object? sender, RoutedEventArgs args)
        {
            await Archipelago.Patch.OpenPatch();
        }

        public void SetPort(int port)
        {
            PortLabel.Text = $"Listening on port {port}";
        }

        public void ConnectDolphin()
        {
            DolphinNoConnectBtn.IsVisible = false;
            DolphinConnectBtn.IsVisible = true;
            DolphinConnectText.IsVisible = false;
            DolphinConnectedText.IsVisible = true;

            Step1Title.Foreground = new SolidColorBrush(Colors.White);
            Step1Title.Text = "1. Connect to the Game";
            Step1Check.IsVisible = true;
        }

        public void DisconnectDolphin()
        {
            DolphinNoConnectBtn.IsVisible = true;
            DolphinConnectBtn.IsVisible = false;
            DolphinConnectText.IsVisible = true;
            DolphinConnectedText.IsVisible = false;

            Step1Title.Foreground = new SolidColorBrush(Colors.Gray);
            Step1Title.Text = "1. Connect to the Game...";
            Step1Check.IsVisible = false;
        }

        public void ConnectRiivolution()
        {
            RiivoNoConnectBtn.IsVisible = false;
            RiivoConnectBtn.IsVisible = true;
            RiivolutionConnectText.IsVisible = false;
            RiivolutionConnectedText.IsVisible = true;
            DolphinNoConnectBtn.IsEnabled = false;
            DolphinNoConnectText.IsVisible = true;
            DolphinConnectText.IsVisible = false;

            Step1Title.Foreground = new SolidColorBrush(Colors.White);
            Step1Title.Text = "1. Connect to the Game";
            Step1Check.IsVisible = true;
        }

        public void DisconnectRiivolution()
        {
            RiivoNoConnectBtn.IsVisible = true;
            RiivoConnectBtn.IsVisible = false;
            RiivolutionConnectText.IsVisible = true;
            RiivolutionConnectedText.IsVisible = false;
            DolphinNoConnectBtn.IsEnabled = true;
            DolphinNoConnectText.IsVisible = false;
            DolphinConnectText.IsVisible = true;

            Step1Title.Foreground = new SolidColorBrush(Colors.Gray);
            Step1Title.Text = "1. Connect to the Game...";
            Step1Check.IsVisible = false;
        }

        public void ConnectArchipelago ()
        {
            Step2Title.Foreground = new SolidColorBrush(Colors.White);
            Step2Check.IsVisible = true;
        }

        public void DisconnectArchipelago ()
        {
            Step2Title.Foreground = new SolidColorBrush(Colors.Gray);
            Step2Check.IsVisible = false;
        }

        public async void ConnectToAP(object? sender, RoutedEventArgs e)
        {
            if (ArchipelagoClient.sInstance is null || ArchipelagoClient.sInstance.login is null)
            {
                if (APServer.Text is null || APServer.Text == "")
                {
                    await ErrorWindowHelper.ShowError("Connect to Archipelago failed", "Please specify a valid address in one of these forms:\n\n- Domain:Port (Example: archipelago.gg:1234)\n- IPAddress:Port (Example: 127.0.0.1:1234)", true);
                    return;
                }
                if (APSlot.Text is null || APSlot.Text == "")
                {
                    await ErrorWindowHelper.ShowError("Connect to Archipelago failed", "Please specify a slot name.\nThe slot name is the name you setup in your SMG2 .yaml file.", true);
                    return;
                }
                var APClient = new ArchipelagoClient(APServer.Text);
                await APClient.Connect(APSlot.Text, APPassword.Text!);
            }
        }
    }
}