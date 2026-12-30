using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Threading;
using Hack.io.Utility;

namespace ArchipelaGalaxy.Network.Packets;
class InitPacket : ToGamePacket
{
    class InitConfig
    {
        public static void Write (MemoryStream msg)
        {
            msg.WriteUInt32((uint)PacketType.Init_Config);
            byte[] data = Archipelago.Config.sInstance!.ToGameFormat();
            msg.WriteInt32(data.Length);
            msg.Write(data);
        }
    }
    class InitStarBlock
    {
        public static void Write (MemoryStream msg)
        {
            msg.WriteUInt32((uint)PacketType.Init_StarBlock);
            Dictionary<(byte, byte), int>? starBlocks = Archipelago.Patch.sInstance!.StarBlockCountsToGame();
            msg.WriteInt32(starBlocks!.Count);
            foreach (((byte world, byte block), int num) in starBlocks)
            {
                msg.WriteByte(world);
                msg.WriteByte((byte)(block - 1));
                msg.WriteInt32(num);
            }
        }
    }
    class InitMusicRando
    {
        public static void Write (MemoryStream msg)
        {
            msg.WriteUInt32((uint)PacketType.Init_MusicRando);
            Dictionary<uint, uint> musics = Archipelago.Patch.sInstance!.MusicMapToGame()!;
            msg.WriteInt32(musics.Count);
            foreach ((uint curFrom, uint curTo) in musics)
            {
                msg.WriteUInt32(curFrom);
                msg.WriteUInt32(curTo);
            }
        }
    }
    class InitGalaxyShuffle
    {
        public static void Write (MemoryStream msg)
        {
            msg.WriteUInt32((uint)PacketType.Init_GalaxyShuffle);
            SortedDictionary<int, int> galaxies = Archipelago.Patch.sInstance!.GalaxiesToGame()!;
            msg.WriteInt32(galaxies.Count);
            foreach ((int curFrom, int curTo) in galaxies)
            {
                msg.WriteInt32(curTo);
            }
        }
    }


    public InitPacket ()
    {
        type = (GamePacket.PacketType)PacketType.Init;
    }

    public async Task<bool> Init ()
    {
        if (Archipelago.Config.sInstance is null)
        {
            var patch = await Dispatcher.UIThread.InvokeAsync(Archipelago.Patch.OpenPatch);
            if (patch is null) 
                return false;
        }

        StreamUtil.PushEndianBig();
        using MemoryStream msg = new();
        
        InitConfig.Write(msg);
        InitStarBlock.Write(msg);
        if (Archipelago.Config.sInstance!.music_rando != 0)
            InitMusicRando.Write(msg);
        if (Archipelago.Config.sInstance.galaxy_shuffle.Length != 0)
            InitGalaxyShuffle.Write(msg);

        msg.WriteUInt32((uint)PacketType.Init_Done);
        msg.WriteUInt32(0);
        data = msg.ToArray();
        return true;
    }
};