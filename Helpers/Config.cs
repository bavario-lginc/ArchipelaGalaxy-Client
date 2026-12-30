using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

class Config
{
    public const string ConfigPath = "Config.json";
    public class ConfigData
    {
        [JsonPropertyName("SMG2IsoPath")]
        public string? SMG2IsoPath;
        [JsonPropertyName("DolphinPath")]
        public string? DolphinPath;
        [JsonPropertyName("DolphinToolPath")]
        public string? DolphinToolPath;
        [JsonPropertyName("IsFlatpak")]
        public bool? IsFlatpak;
        
        public class GeneratedMod
        {
            public required string Addr;
            public required ushort Port;
        }
        [JsonPropertyName("GeneratedMods")]
        public List<GeneratedMod>? GeneratedMods;
    }
    public static ConfigData? data;

    public static void Init ()
    {
        if (!File.Exists(ConfigPath))
        {
            File.WriteAllText(ConfigPath, "{}");
        }
        string jsonString = File.ReadAllText(ConfigPath);
        var options = new JsonSerializerOptions
        {
            IncludeFields = true,
            Converters = { new JsonStringEnumConverter() }
        };
        data = JsonSerializer.Deserialize<ConfigData>(jsonString, options)!;
    }

    public static void Save ()
    {
        var options = new JsonSerializerOptions
        {
            IncludeFields = true,
            Converters = { new JsonStringEnumConverter() }
        };
        string jsonString = JsonSerializer.Serialize(data, options);
        File.WriteAllText(ConfigPath, jsonString);
    }
}