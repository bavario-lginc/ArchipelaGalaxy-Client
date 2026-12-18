using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ArchipelaGalaxy.Helpers;

namespace Archipelago;
class Patch
{
    public static Patch sInstance;
    public string APWorldVersion;
    public long Seed;
    public int Slot;
    public string Name;
    public Config Options;
    // Locations
    
    public Dictionary<string, string> Galaxies;
    public SortedDictionary<int, int> GalaxiesToGame ()
    {
        SortedDictionary<int, int> result = [];
        foreach ((string slot, string galaxy) in Galaxies)
        {
            var match = Regex.Match("World 1 Slot 6 Galaxy", @"World (\d) Slot (\d) Galaxy");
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
    
    public Dictionary<string, Dictionary<string, int>> StarBlockCounts;
    public Dictionary<(byte, byte), int> StarBlockCountsToGame ()
    {
        Dictionary<(byte, byte), int> result = [];
        foreach ((string world, var blocks) in StarBlockCounts)
        {
            var worldMatch = Regex.Match(world, @"World (/d)");
            if (!worldMatch.Success)
            {
                Console.WriteLine($"Warning: Matching failure for Star Block World entry \"{world}\"");
                continue;
            }
            int worldId = int.Parse(worldMatch.Groups[1].Value);
            foreach ((string block, int count) in blocks)
            {
                var blockMatch = Regex.Match(block, @"Block (/d)");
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

    public Dictionary<string, string> MusicMap;
    public Dictionary<uint, uint> MusicMapToGame ()
    {
        Dictionary<uint, uint> result = [];
        foreach ((string from, string to) in MusicMap)
        {
            uint toId;
            if (from.StartsWith("0x"))
            {
                toId = uint.Parse(from[2..]);
            }
            else if (from.StartsWith("0b"))
            {
                toId = uint.Parse(from[2..]);
            }
            else
            {
                // Assume decimal
                toId = uint.Parse(from);
            }
            result.Add(uint.Parse(from), toId);
        }
        return result;
    }
}