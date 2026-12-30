using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using ArchipelaGalaxy.Helpers;
using Avalonia.Platform.Storage;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia;
using System.Threading.Tasks;
using System.IO;
using System.IO.Compression;
using ArchipelaGalaxy.Views;

namespace Archipelago;
class Patch
{
    public static readonly string OutputPath = "Output";
    public static async Task<Patch?> OpenPatch ()
    {
        if (Application.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            Console.WriteLine("Opening Patch...");
            IReadOnlyList<FilePickerFileType> PickerExtension = [new("APSMG2") { Patterns = ["*.apsmg2", "*.zip"] }];
            FilePickerOpenOptions OpenOptions = new() {
                AllowMultiple = false,
                FileTypeFilter = PickerExtension,
                Title = "Please select your .apsmg2 Patch"
            };
            var files = await AvaloniaHelper.OpenFilePicker(desktop.MainWindow, OpenOptions);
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
                return Load(File.ReadAllText(Path.Combine(outputPath, "patch.json")));
            }
            else
            {
                var errorWindow = new ErrorWindow("Invalid .apsmg2 Patch", "You specified an invalid .apsmg2 Patch.");
                errorWindow.Show();
                return null;
            }
        }
        return null;
    }
    public static Patch Load (string jsonString)
    {
        var options = new JsonSerializerOptions
        {
            IncludeFields = true,
            Converters = { new JsonStringEnumConverter() }
        };
        return sInstance = JsonSerializer.Deserialize<Patch>(jsonString, options)!;
    }

    public static Patch? sInstance;
    public Config? Options;
    public string Name;
    
    public class LocationMapping
    {
        public uint player;
        public string name;
        public string game;
        public string classification;
        public uint location_id;
    }
    public Dictionary<string, LocationMapping> Locations;
    
    public Dictionary<string, string>? Galaxies;
    public SortedDictionary<int, int>? GalaxiesToGame ()
    {
        if (Galaxies is null) 
            return null;

        SortedDictionary<int, int> result = [];
        foreach ((string slot, string galaxy) in Galaxies)
        {
            var match = Regex.Match(slot, @"World (\d) Slot (\d) Galaxy");
            if (!match.Success)
            {
                Console.WriteLine($"Warning: Matching failure for Galaxy Shuffle slot \"{slot}\"");
                continue;
            }
            int slotId = (int.Parse(match.Groups[1].Value) - 1) * 7 + (int.Parse(match.Groups[2].Value) - 1);
            int toId = Array.IndexOf(GameConverter.Galaxies, galaxy);
            result.Add(slotId, toId);
        }
        return result;
    }
    
    [JsonPropertyName("Star Block Counts")]
    public Dictionary<string, Dictionary<string, int>>? StarBlockCounts;
    public Dictionary<(byte, byte), int>? StarBlockCountsToGame ()
    {
        if (StarBlockCounts is null) 
            return null;

        Dictionary<(byte, byte), int> result = [];
        foreach ((string world, var blocks) in StarBlockCounts)
        {
            var worldMatch = Regex.Match(world, @"World (\d)");
            if (!worldMatch.Success)
            {
                Console.WriteLine($"Warning: Matching failure for Star Block World entry \"{world}\"");
                continue;
            }
            int worldId = int.Parse(worldMatch.Groups[1].Value);
            foreach ((string block, int count) in blocks)
            {
                var blockMatch = Regex.Match(block, @"Block (\d)");
                if (!blockMatch.Success)
                {
                    Console.WriteLine($"Warning: Matching failure for Star Block Block entry \"{block}\"");
                    continue;
                }
                int blockId = int.Parse(blockMatch.Groups[1].Value);
                result.Add(((byte)worldId, (byte)blockId), count);
            }
        }
        return result;
    }

    [JsonPropertyName("Music Map")]
    public Dictionary<string, uint>? MusicMap;
    public Dictionary<uint, uint>? MusicMapToGame ()
    {
        if (MusicMap is null)
            return null;

        Dictionary<uint, uint> result = [];
        foreach ((string from, uint to) in MusicMap)
        {
            uint fromId;
            if (from.StartsWith("0x"))
            {
                fromId = uint.Parse(from[2..]);
            }
            else if (from.StartsWith("0b"))
            {
                fromId = uint.Parse(from[2..]);
            }
            else
            {
                // Assume decimal
                fromId = uint.Parse(from);
            }
            result.Add(fromId, to);
        }
        return result;
    }
}