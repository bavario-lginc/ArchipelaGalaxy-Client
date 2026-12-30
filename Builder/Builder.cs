using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using ArchipelaGalaxy.Helpers;
using ArchipelaGalaxy.Network;
using ArchipelaGalaxy.Views;
using Hack.io.Utility;

class Builder
{
    public const string PatchPath = "Patch/";
    public const string ModOutputFolder = "Output";
    public const string ModRootFolderName = "SMG2AP";
    public const string RiivolutionFolderName = "riivolution";
    public static bool IsGeneratedMod ()
    {
        return (Config.data!.GeneratedMods is not null && Config.data.GeneratedMods.Count > 0);
    }
    public static bool GenerateModPreset (string toPath, string? isoPath, string gameidWithRegion)
    {
        string jsonString = File.ReadAllText(Path.Combine(PatchPath, gameidWithRegion, "ModPreset.json"));
        var options = new JsonSerializerOptions
        {
            IncludeFields = true,
            Converters = { new JsonStringEnumConverter() }
        };
        var preset = JsonSerializer.Deserialize<ModPreset>(jsonString, options);
        if (preset is null || isoPath is null) 
            return false;
        preset.baseFile = isoPath;
        preset.riivolution.patches[0].root = Path.GetFullPath(toPath);
        preset.riivolution.patches[0].xml = Path.GetFullPath(Path.Combine(toPath, RiivolutionFolderName, gameidWithRegion + ".xml"));
        File.WriteAllText(Path.Combine(toPath, $"{ModRootFolderName}.json"), JsonSerializer.Serialize(preset, options));
        return true;
    }
    private static string FindModOutputPath ()
    {
        if (Config.data!.GeneratedMods is null)
        {
            Config.data!.GeneratedMods = [];
            Config.Save();
        }
        return Path.Combine(ModOutputFolder, $"Mod_{Config.data!.GeneratedMods.Count}", ModRootFolderName);
    }
    public static async Task<bool> GenerateMod (string smg2Path, string? smg1Path, string gameidWithRegion, string outputPath)
    {
        bool fullyGenerated = false;
        string patchPath = Path.Combine(PatchPath, gameidWithRegion);
        if (!Directory.Exists(patchPath))
        {
            bool success = await PatchDownloader.GetPatch(gameidWithRegion);
            if (!success)
                return false;
        }
        string toPath = FindModOutputPath();
        if (Directory.Exists(toPath))
        {
            Directory.Delete(toPath, true);
        }
        string riivoDest = Path.Combine(toPath, "..", RiivolutionFolderName);
        if (Directory.Exists(riivoDest))
        {
            Directory.Delete(riivoDest, true);
        }
        Directory.CreateDirectory(toPath);
        try
        {
            Console.WriteLine("Applying copy patches...");
            foreach (string copyPatchFile in Directory.GetFiles(Path.Combine(patchPath, "copy")))
            {
                string jsonString = File.ReadAllText(copyPatchFile);
                CopyPatches patches = CopyPatches.Load(jsonString);
                if (!await patches.ApplyAll(smg2Path, smg1Path, Path.Combine(patchPath, "copy"), toPath))
                {
                    Console.WriteLine("Stop.");
                    return false;
                }
            }
            Console.WriteLine("Applying arc patches...");
            foreach (string arcPatchFile in Directory.GetFiles(Path.Combine(patchPath, "arc")))
            {
                string jsonString = File.ReadAllText(arcPatchFile);
                RarcPatches patches = RarcPatches.Load(jsonString);
                if (!await patches.ApplyAll(smg2Path, Path.Combine(patchPath, "arc"), toPath))
                {
                    Console.WriteLine("Stop.");
                    return false;
                }
            }
            Console.WriteLine("Applying bcsv patches...");
            foreach (string bcsvPatchFile in Directory.GetFiles(Path.Combine(patchPath, "bcsv")))
            {
                string jsonString = File.ReadAllText(bcsvPatchFile);
                BcsvPatches patches = BcsvPatches.Load(jsonString);
                if (!await patches.ApplyAll(smg2Path, toPath))
                {
                    Console.WriteLine("Stop.");
                    return false;
                }
            }
            Console.WriteLine("Applying brfnt patches...");
            foreach (string brfntPatchFile in Directory.GetFiles(Path.Combine(patchPath, "brfnt")))
            {
                string jsonString = File.ReadAllText(brfntPatchFile);
                BrfntPatches patches = BrfntPatches.Load(jsonString);
                foreach (string languageDir in Directory.GetDirectories(Path.Combine(patchPath, "msbt")))
                {
                    string curDir = new DirectoryInfo(languageDir).Name ?? throw new NullReferenceException();
                    if (!await patches.ApplyAll(Path.Combine(smg2Path, "LocalizeData", curDir), Path.Combine(patchPath, "brfnt"), Path.Combine(toPath, "LocalizeData", curDir)))
                    {
                        Console.WriteLine("Stop.");
                        return false;
                    }
                }
            }
            Console.WriteLine("Applying brk patches...");
            foreach (string brkPatchFile in Directory.GetFiles(Path.Combine(patchPath, "brk")))
            {
                string jsonString = File.ReadAllText(brkPatchFile);
                BrkPatches patches = BrkPatches.Load(jsonString);
                if (!await patches.ApplyAll(smg2Path, toPath))
                {
                    Console.WriteLine("Stop.");
                    return false;
                }
            }
            Console.WriteLine("Applying msbf patches...");
            foreach (string msbfPatchFile in Directory.GetFiles(Path.Combine(patchPath, "msbf")))
            {
                string jsonString = File.ReadAllText(msbfPatchFile);
                MsbfPatches patches = MsbfPatches.Load(jsonString);
                foreach (string languageDir in Directory.GetDirectories(Path.Combine(patchPath, "msbt")))
                {
                    string curDir = new DirectoryInfo(languageDir).Name ?? throw new NullReferenceException();
                    if (!await patches.ApplyAll(Path.Combine(smg2Path, "LocalizeData", curDir, "MessageData"), Path.Combine(toPath, "LocalizeData", curDir, "MessageData")))
                    {
                        Console.WriteLine("Stop.");
                        return false;
                    }
                }
            }
            Console.WriteLine("Applying msbt patches...");
            string msbtPatchPath = Path.Combine(patchPath, "msbt");
            foreach (string msbtPatchFile in Directory.GetFiles(msbtPatchPath))
            {
                string jsonString = File.ReadAllText(msbtPatchFile);
                MsbtPatches patches = MsbtPatches.Load(jsonString);
                foreach (string languageDir in Directory.GetDirectories(msbtPatchPath))
                {
                    string curDir = new DirectoryInfo(languageDir).Name ?? throw new NullReferenceException();
                    if (!await patches.ApplyAll(Path.Combine(smg2Path, "LocalizeData", curDir, "MessageData"), languageDir, Path.Combine(toPath, "LocalizeData", curDir, "MessageData")))
                    {
                        Console.WriteLine("Stop.");
                        return false;
                    }
                }
            }
            Console.WriteLine("Adding Connection.bin...");
            Directory.CreateDirectory(Path.Combine(toPath, "ArchipelagoData"));
            StreamUtil.PushEndianBig();
            using FileStream fs = new(Path.Combine(toPath, "ArchipelagoData", "Connection.bin"), FileMode.Create);
            byte[] addr = new byte[4];
            int writtenBytes;
            GameClient.sInstance!.receiver.listener.addr.TryWriteBytes(addr, out writtenBytes);
            if (writtenBytes != 4)
            {
                await ErrorWindowHelper.ShowError("Failed to generate Patch", "Failed to generate Patch:\nIP Address could not be converted into 4 bytes.", true);
                return false;
            }
            fs.Write(addr);
            fs.WriteUInt16((ushort)GameClient.sInstance.receiver.listener.port);

            Config.data!.GeneratedMods!.Add(new()
            {
                Addr = GameClient.sInstance!.receiver.listener.addr.ToString(),
                Port = (ushort)GameClient.sInstance.receiver.listener.port
            });
            Config.Save();
            
            Console.WriteLine("Copying Riivolution .xml...");
            Directory.CreateDirectory(riivoDest);
            File.Copy(Path.Combine(PatchPath, gameidWithRegion, gameidWithRegion + ".xml"), Path.Combine(riivoDest, gameidWithRegion + ".xml"));
            Console.WriteLine("Done!");
            fullyGenerated = true;
            return true;
        }
        finally
        {
            string modPath = Path.Combine(toPath, "..");
            if (!fullyGenerated)
            {
                if (Directory.Exists(modPath))
                {
                    Directory.Delete(modPath, true);
                }
            }
            else
            {
                GenerateModPreset(modPath, DolphinHelper.smg2IsoPath, gameidWithRegion);
                FileHelper.CopyFiles(modPath, outputPath);
            }
        }
    }
}