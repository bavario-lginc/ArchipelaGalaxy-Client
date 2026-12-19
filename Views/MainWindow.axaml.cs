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
using static GameClient.Sender;

namespace ArchipelaGalaxy.Views {

    public partial class MainWindow : Window {
        public static readonly string OutputPath = "Output";

        public MainWindowViewModel ViewModel {
            get => (MainWindowViewModel)DataContext!;
            set => DataContext = value;
        }

        public MainWindow() {
            InitializeComponent();
            ViewModel = new MainWindowViewModel();
        }

        private void OpenDolphinPrompt ()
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
            Console.WriteLine("Opening Patch...");
            IReadOnlyList<FilePickerFileType> PickerExtension = [new("APSMG2") { Patterns = ["*.apsmg2", "*.zip"] }];
            FilePickerOpenOptions OpenOptions = new() {
                AllowMultiple = false,
                FileTypeFilter = PickerExtension,
                Title = "Please select your .apsmg2 Patch"
            };
            var files = await AvaloniaHelper.OpenFilePicker(this, OpenOptions);
            if (files is not null && files.Count > 0)
            {
                var outputPath = Path.Combine(OutputPath, "AP_Patch");
                if (Directory.Exists(outputPath))
                {
                    Directory.Delete(outputPath, true);
                }
                Directory.CreateDirectory(outputPath);

                var apsmg2 = ZipFile.Open(files[0].TryGetLocalPath(), ZipArchiveMode.Read);
                apsmg2.ExtractToDirectory(outputPath);
                Archipelago.Patch.Load(File.ReadAllText(Path.Combine(outputPath, "patch.json")));
            }
            else
            {
                var errorWindow = new ErrorWindow("Invalid .apsmg2 Patch", "You specified an invalid .apsmg2 Patch.");
                await errorWindow.ShowDialog(this);
            }
        }
    }
}