using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Hack.io.Utility;

namespace Archipelago;
class Config
{
    public Config ()
    {
        sInstance = this;
    }
    public enum ConfigSectionType
    {
        General,
        Unlockable,
        Location,
        Progression,
        Comets,
        Customization,
        End
    };

    public enum Goal
    {
        GalaxyGenerator,
        GreenStarCutscene,
        Grandmaster,
        PerfectRun
    };
    public enum GreenStarBehavior
    {
        PowerStars,
        GreenStars,
        Disabled
    };
    public enum MoveRandoType
    {
        Off,
        Progessive,
        Separate
    };
    public enum WorldUnlockType
    {
        Full,
        Progressive,
        Individual
    };
    public enum GreenStarUnlockType
    {
        Off = 0,
        UnlockAlways = 1,
        UnlockGlobal = 3,
        UnlockWorld = 4,
        UnlockVanilla = 2,
    };
    public enum TicoFatUnlockType
    {
        Always,
        Global,
        Individual,
    };
    public enum CometUnlockType
    {
        Off,
        Full,
        Category
    };
    public enum CometRequirementType
    {
        Off,
        Medal,
        Mission,
        Both
    };
    public enum ItemSpoilerType
    {
        Off,
        TrapsDisguised,
        TrapsShown
    };

    public Goal goal;
    public bool death_link;
    
    public byte music_rando;
    public string[] galaxy_shuffle = [];
    public GreenStarBehavior green_star_behavior;
    public byte powerup_consumables;
    public byte confirm_smg1;
    public byte scale_galaxy_models;


    public MoveRandoType move_rando;
    public byte powerup_rando;
    public byte yoshi_rando;
    public byte object_rando;

    public byte mailtoad_letters;
    public byte passengers;
    public byte bonus_teleporters;
    public byte launch_stars;
    public byte pipesanity;

    public WorldUnlockType world_shuffle;
    public GreenStarUnlockType enable_green_stars;
    public TicoFatUnlockType starbit_luma_locks;
    public TicoFatUnlockType coin_luma_locks;
    //public uint[] final_star_blocks = [];
    public Dictionary<string, uint> starbit_luma_counts = [];
    public Dictionary<string, uint> coin_luma_counts = [];
    
    public CometUnlockType comet_items;
    public CometRequirementType comet_mission;
    public uint active_comets_game;
    public uint active_comets_world;

    public byte green_star_boot_out;
    public ItemSpoilerType star_spoiler;

    public static Config? sInstance;

    public byte[] ToGameFormat ()
    {
        using MemoryStream strm = new();
        StreamUtil.PushEndianBig();
        List<byte> toWrite;
        
        // General config
        strm.WriteByte((byte)ConfigSectionType.General);
        strm.WriteByte(0);      // Offset
        strm.WriteUInt16(5);    // Size
        toWrite = [
            music_rando,
            galaxy_shuffle.Length > 0 ? (byte)1 : (byte)0,
            green_star_behavior == GreenStarBehavior.PowerStars ? (byte)1 : (byte)0,
            powerup_consumables,
            confirm_smg1
        ];
        strm.Write([.. toWrite], 0, toWrite.Count);

        // Item configs
        strm.WriteByte((byte)ConfigSectionType.Unlockable);
        strm.WriteByte(0);      // Offset
        strm.WriteUInt16(6);    // Size
        toWrite = [
            (byte)move_rando,
            powerup_rando,
            yoshi_rando,
            object_rando,
            launch_stars,
            pipesanity
        ];
        strm.Write([.. toWrite], 0, toWrite.Count);

        // Location configs
        strm.WriteByte((byte)ConfigSectionType.Location);
        strm.WriteByte(0);      // Offset
        strm.WriteUInt16(5);    // Size
        toWrite = [
            mailtoad_letters,
            passengers,
            bonus_teleporters,
            launch_stars,
            pipesanity
        ];
        strm.Write([.. toWrite], 0, toWrite.Count);

        // Progression configs
        strm.WriteByte((byte)ConfigSectionType.Progression);
        strm.WriteByte(0);      // Offset
        strm.WriteUInt16(60);   // Size
        
        strm.WriteByte((byte)world_shuffle);
        strm.WriteByte((byte)enable_green_stars);
        strm.WriteByte((byte)starbit_luma_locks);
        strm.WriteByte((byte)coin_luma_locks);
        foreach ((string key, uint cost) in starbit_luma_counts)
        {
            strm.WriteUInt32(cost);
        }
        foreach ((string key, uint cost) in coin_luma_counts)
        {
            strm.WriteUInt32(cost);
        }

        // Comets configs
        strm.WriteByte((byte)ConfigSectionType.Comets);
        strm.WriteByte(0);      // Offset
        strm.WriteUInt16(11);   // Size

        strm.WriteUInt32(active_comets_game);
        strm.WriteUInt32(active_comets_world);
        strm.WriteByte(comet_mission switch
        {
            CometRequirementType.Mission => 1,
            CometRequirementType.Both => 1,
            _ => 0
        });
        strm.WriteByte(comet_mission switch
        {
            CometRequirementType.Medal => 1,
            CometRequirementType.Both => 1,
            _ => 0
        });
        strm.WriteByte((byte)comet_items);

        // Customization configs
        strm.WriteByte((byte)ConfigSectionType.Customization);
        strm.WriteByte(0);      // Offset
        strm.WriteUInt16(3);    // Size
        toWrite = [
            green_star_boot_out,
            scale_galaxy_models,
            (byte)star_spoiler
        ];
        strm.Write([.. toWrite], 0, toWrite.Count);

        return strm.ToArray();
    }
}