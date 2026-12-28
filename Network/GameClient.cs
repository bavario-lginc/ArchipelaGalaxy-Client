using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ArchipelaGalaxy.Views;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Metadata;
using Avalonia.Threading;
using Hack.io.Utility;
using static Archipelago.Patch;

class GameClient
{
    public class Sender
    {
        public GameClient gameClient;
        public TcpClient sender;
        public enum PacketType
        {
            Init,
            Init_Config,
            Init_StarBlock,
            Init_MusicRando,
            Init_GalaxyShuffle,
            Init_Done,
            ReceiveItem,
            NotifyItem,
            DeathLink
        };
        public enum NotifyType
        {
            Receive,
            Send,
            Self
        };

        public Sender (GameClient gameClient, int port)
        {
            this.gameClient = gameClient;
            this.sender = new TcpClient(new IPEndPoint(IPAddress.Any, port));
        }

        private void SendData (byte[] data)
        {
            var strm = sender.GetStream();
            strm.Write(data, 0, data.Length);
        }

        public async Task<bool> SendInitData ()
        {
            if (Archipelago.Config.sInstance is null)
            {
                var patch = await Dispatcher.UIThread.InvokeAsync(Archipelago.Patch.OpenPatch);
                if (patch is null) 
                    return false;
            }

            using MemoryStream msg = new();
            StreamUtil.PushEndianBig();
            msg.WriteUInt32((uint)PacketType.Init);
            msg.WriteUInt32(0); // Size placeholder

            void Init_Config ()
            {
                msg.WriteUInt32((uint)PacketType.Init_Config);
                byte[] data = Archipelago.Config.sInstance!.ToGameFormat();
                msg.WriteInt32(data.Length);
                msg.Write(data);
            }
            Init_Config();

            void Init_StarBlock ()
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
            Init_StarBlock();

            void Init_MusicRando ()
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
            if (Archipelago.Config.sInstance!.music_rando != 0)
                Init_MusicRando();

            void Init_GalaxyShuffle ()
            {
                msg.WriteUInt32((uint)PacketType.Init_GalaxyShuffle);
                SortedDictionary<int, int> galaxies = Archipelago.Patch.sInstance!.GalaxiesToGame()!;
                msg.WriteInt32(galaxies.Count);
                foreach ((int curFrom, int curTo) in galaxies)
                {
                    msg.WriteInt32(curTo);
                }
            }
            if (Archipelago.Config.sInstance.galaxy_shuffle.Length != 0)
                Init_GalaxyShuffle();

            msg.WriteUInt32((uint)PacketType.Init_Done);
            msg.WriteUInt32(0);
            uint size = (uint)msg.Position - 8;
            msg.Position = 4;
            msg.WriteUInt32(size);
            SendData(msg.ToArray());
            return true;
        }

        public bool SendItem (uint itemId)
        {
            StreamUtil.PushEndianBig();
            using MemoryStream msg = new();
            msg.WriteUInt32((uint)PacketType.ReceiveItem);
            msg.WriteInt32(4);
            msg.WriteUInt32(itemId);
            SendData(msg.ToArray());
            return true;
        }

        public bool SendNotifyItem (uint itemId, NotifyType notifyType)
        {
            StreamUtil.PushEndianBig();
            foreach (LocationMapping loc in Archipelago.Patch.sInstance!.Locations.Values)
            {
                if (loc.location_id == itemId)
                {
                    using MemoryStream msg = new();
                    msg.WriteUInt32((uint)PacketType.NotifyItem);
                    msg.WriteInt32(0);
                    msg.WriteInt32(loc.name.Length);
                    msg.WriteInt32(4);
                    msg.WriteInt32(0);
                    msg.WriteByte((byte)notifyType);
                    /*msg.WriteString(loc.name, Encoding.ASCII);
                    msg.WriteString("blud", Encoding.ASCII);*/
                    msg.Write(Encoding.ASCII.GetBytes(loc.name));
                    msg.Write(Encoding.ASCII.GetBytes("blud"));
                    int size = (int)(msg.Position - 8);
                    msg.Position = 4;
                    msg.WriteInt32(size);
                    SendData(msg.ToArray());
                    return true;
                }
            }
            return false;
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
    public class Receiver
    {
        public Receiver (GameClient gameClient, int port)
        {
            this.gameClient = gameClient;
            listener = new(this, port);
        }
        public GameClient gameClient;
        public enum PacketType
        {
            InitVersion,
            Ready,
            GotLocation,
            SendDeath,
            ZoneChange
        };
        public class ListenerThread
        {
            ~ListenerThread ()
            {
                Stop();
            }
            public GameClient.Receiver receiver;
            public TcpListener server;
            public Thread listenerThread;
            public TcpClient? client;
            public ListenerThread (GameClient.Receiver receiver, int port)
            {
                this.receiver = receiver;
                server = new TcpListener(Network.GetLocalIP(), port);
                listenerThread = new Thread(new ThreadStart(() => Run()));
                Start();
                MainWindowHelper.SetPort(port);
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
                client?.Close();
                server.Stop();
            }
            public async void Run ()
            {
                while (true)
                {
                    client = server.AcceptTcpClient();
                    try {
                        while (true)
                        {
                            var strm = client.GetStream();
                            byte[] packetType = new byte[4];
                            strm.ReadExactly(packetType, 0, 4);
                            byte[] packetSize = new byte[4];
                            strm.ReadExactly(packetSize, 0, 4);

                            PacketType type = (PacketType)BinaryPrimitives.ReadUInt32BigEndian(packetType);
                            int size = BinaryPrimitives.ReadInt32BigEndian(packetSize);

                            byte[] packet = new byte[size];
                            strm.ReadExactly(packet, 0, size);

                            await receiver.ReceivePacket(type, (uint)size, packet, client);
                        }
                    } 
                    catch (Exception e) when (e is IOException || e is EndOfStreamException)
                    {
                        Console.WriteLine("Connection closed!");
                        MainWindowHelper.DisconnectDolphin();
                        MainWindowHelper.DisconnectRiivolution();
                    }
                }
            }
        }
        public ListenerThread listener;

        public async Task ReceivePacket (PacketType packetType, uint size, byte[] packet, TcpClient client)
        {
            switch (packetType)
            {
                case PacketType.InitVersion:
                    uint version = BinaryPrimitives.ReadUInt32BigEndian(packet);
                    /*if (gameClient.expectedGameVersion < version)
                    {
                        Console.WriteLine("Error: Client is outdated!");
                        // Handle that
                        return;
                    }
                    else if (gameClient.expectedGameVersion > version)
                    {
                        Console.WriteLine("Error: Game is outdated!");
                        // Handle that
                        return;
                    }*/
                    gameClient.sender.sender = client;
                    await gameClient.sender.SendInitData();
                    break;
                case PacketType.Ready:
                    if (
                        size == 5
                        && packet[1] == 1   // Config
                        && packet[2] == 1   // StarBlock
                        && packet[3] == Archipelago.Config.sInstance!.music_rando
                        && packet[4] == (Archipelago.Config.sInstance.galaxy_shuffle.Length > 0 ? 1 : 0)
                    ) {
                        Console.WriteLine("Init successful!");
                        if (packet[0] == 1)
                        {
                            MainWindowHelper.ConnectDolphin();
                        }
                        else
                        {
                            MainWindowHelper.ConnectRiivolution();
                        }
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
                    ArchipelagoClient.sInstance!.SendLocations([BinaryPrimitives.ReadUInt32BigEndian(packet)]);
                    break;
                case PacketType.SendDeath:
                    ArchipelagoClient.sInstance!.SendDeath((ArchipelagoClient.DeathCause)BinaryPrimitives.ReadUInt32BigEndian(packet));
                    break;
                case PacketType.ZoneChange:
                    //ArchipelagoClient.sInstance!.SendZoneUpdate(BinaryPrimitives.ReadUInt32BigEndian(packet));
                    break;
            }
        }
    }

    public static GameClient? sInstance;

    public int port;
    public uint expectedGameVersion;

    public Sender sender;
    public Receiver receiver;

    public GameClient (int port, uint expectedGameVersion)
    {
        this.port = port;
        this.expectedGameVersion = expectedGameVersion;
        this.sender = new Sender(this, port);
        this.receiver = new Receiver(this, port);
        sInstance = this;
        Network.GameClient = this;
    }

    public async Task Start ()
    {
        receiver.listener.Start();
    }
    public void Close ()
    {
        receiver.listener.Stop();
    }
}