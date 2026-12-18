using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using ArchipelaGalaxy.Views;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Metadata;
using Hack.io.Utility;

class GameClient
{
    public class Sender
    {
        public GameClient gameClient;
        public TcpClient sender;
        public enum PacketType
        {
            Init_Config,
            Init_StarBlock,
            Init_MusicRando,
            Init_GalaxyShuffle,
            Init_Done,
            GotItem,
            DeathLink
        };

        public Sender (GameClient gameClient, int port)
        {
            this.gameClient = gameClient;
            this.sender = new TcpClient(Network.GetLocalIP().ToString(), port);
        }

        private void SendData (byte[] data)
        {
            var strm = sender.GetStream();
            strm.Write(data, 0, data.Length);
        }

        public bool SendInitData ()
        {
            void Init_Config ()
            {
                using MemoryStream msg = new();
                msg.WriteUInt32((uint)PacketType.Init_Config);
                byte[] data = Archipelago.Config.sInstance!.ToGameFormat();
                msg.WriteInt32(data.Length);
                msg.Write(data);
                SendData(msg.ToArray());
            }
            Init_Config();

            void Init_StarBlock ()
            {
                using MemoryStream msg = new();
                msg.WriteUInt32((uint)PacketType.Init_StarBlock);
                Dictionary<(byte, byte), int> starBlocks = Archipelago.Patch.sInstance!.StarBlockCountsToGame();
                msg.WriteInt32(starBlocks.Count * 6);
                foreach (((byte world, byte block), int num) in starBlocks)
                {
                    msg.WriteByte(world);
                    msg.WriteByte(block);
                    msg.WriteInt32(num);
                }
                SendData(msg.ToArray());
            }
            Init_StarBlock();

            void Init_MusicRando ()
            {
                using MemoryStream msg = new();
                msg.WriteUInt32((uint)PacketType.Init_MusicRando);
                Dictionary<uint, uint> musics = Archipelago.Patch.sInstance!.MusicMapToGame();
                msg.WriteInt32(musics.Count * 8);
                foreach ((uint curFrom, uint curTo) in musics)
                {
                    msg.WriteUInt32(curFrom);
                    msg.WriteUInt32(curTo);
                }
                SendData(msg.ToArray());
            }
            if (Archipelago.Config.sInstance!.music_rando != 0)
                Init_MusicRando();

            void Init_GalaxyShuffle ()
            {
                using MemoryStream msg = new();
                msg.WriteUInt32((uint)PacketType.Init_GalaxyShuffle);
                SortedDictionary<int, int> galaxies = Archipelago.Patch.sInstance!.GalaxiesToGame();
                msg.WriteInt32(galaxies.Count * 4);
                foreach ((int curFrom, int curTo) in galaxies)
                {
                    msg.WriteInt32(curTo);
                }
                SendData(msg.ToArray());
            }
            if (Archipelago.Config.sInstance!.galaxy_shuffle.Length != 0)
                Init_GalaxyShuffle();

            using MemoryStream msg = new();
            msg.WriteUInt32((uint)PacketType.Init_Done);
            msg.WriteUInt32(0);
            SendData(msg.ToArray());
            return true;
        }

        public bool SendItem (uint itemId)
        {
            using MemoryStream msg = new();
            msg.WriteUInt32((uint)PacketType.GotItem);
            msg.WriteInt32(4);
            msg.WriteUInt32(itemId);
            SendData(msg.ToArray());
            return true;
        }

        public bool SendDeath ()
        {
            using MemoryStream msg = new();
            msg.WriteUInt32((uint)PacketType.DeathLink);
            msg.WriteInt32(0);
            SendData(msg.ToArray());
            return true;
        }
        
    }
    public class Receiver(GameClient gameClient)
    {
        public GameClient gameClient = gameClient;
        public enum PacketType
        {
            InitVersion,
            Ready,
            GotLocation,
            SendDeath
        };
        private class ListenerThread
        {
            public GameClient.Receiver receiver;
            public TcpListener server;
            public Thread listenerThread;
            public ListenerThread (GameClient.Receiver receiver, int port)
            {
                this.receiver = receiver;
                server = new TcpListener(Network.GetLocalIP(), port);
                listenerThread = new Thread(new ThreadStart(() => Run()));
            }
            public bool Start ()
            {
                try
                {
                    server.Start();
                    listenerThread.Start();
                    return true;
                }
                catch (Exception e)
                {
                    var errorWindow = new ErrorWindow("Error while connecting to Game", e.Message);
                    errorWindow.Show();
                    return false;
                }
            }
            public void Stop ()
            {
                listenerThread.Interrupt();
                server.Stop();
            }
            public void Run ()
            {
                while (true)
                {
                    using TcpClient client = server.AcceptTcpClient();
                    var strm = client.GetStream();
                    PacketType packetType = (PacketType)strm.ReadUInt32();
                    uint size = strm.ReadUInt32();
                    byte[] packet = new byte[size];
                    strm.ReadExactly(packet, 0, (int)size);

                    receiver.ReceivePacket(packetType, size, packet);
                }
            }
        }

        public void ReceivePacket (PacketType packetType, uint size, byte[] packet)
        {
            switch (packetType)
            {
                case PacketType.InitVersion:
                    uint version = uint.Parse(packet);
                    if (gameClient.expectedGameVersion < version)
                    {
                        Console.WriteLine("Error: Client is outdated!");
                        // Handle that
                    }
                    else if (gameClient.expectedGameVersion > version)
                    {
                        Console.WriteLine("Error: Game is outdated!");
                        // Handle that
                    }
                    break;
                case PacketType.Ready:
                    if (
                        size == 4
                        && packet[0] == 1   // Config
                        && packet[1] == 1   // StarBlock
                        && packet[2] == (gameClient.isInitMusicRando ? 1 : 0)
                        && packet[3] == (gameClient.isInitGalaxyShuffle ? 1 : 0)
                    ) {
                        Console.WriteLine("Init successful!");
                        // Notify success
                    } else {
                        Console.WriteLine("Init error!");
                        Console.Write("Got packet: ");
                        foreach (byte pbyte in packet)
                        {
                            Console.Write(pbyte + " ");
                        }
                        // Notify error
                    }
                    break;
                case PacketType.GotLocation:
                    ArchipelagoClient.sInstance!.SendLocations([(uint.Parse(packet))]);
                    break;
                case PacketType.SendDeath:
                    ArchipelagoClient.sInstance!.SendDeath((ArchipelagoClient.DeathCause)uint.Parse(packet));
                    break;
            }
        }
    }

    public int port;
    public uint expectedGameVersion;
    public bool isInitMusicRando;
    public bool isInitGalaxyShuffle;

    public Sender sender;
    public Receiver receiver;

    public GameClient (int port, uint expectedGameVersion, bool isInitMusicRando, bool isInitGalaxyShuffle)
    {
        this.port = port;
        this.expectedGameVersion = expectedGameVersion;
        this.isInitMusicRando = isInitMusicRando;
        this.isInitGalaxyShuffle = isInitGalaxyShuffle;
        this.sender = new Sender(this, port);
        this.receiver = new Receiver(this);
    }
}