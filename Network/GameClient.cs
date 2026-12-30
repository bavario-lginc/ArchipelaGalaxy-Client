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
using ArchipelaGalaxy.Helpers;
using ArchipelaGalaxy.Network.Packets;
using ArchipelaGalaxy.Views;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Metadata;
using Avalonia.Threading;
using Hack.io.Utility;
using static ArchipelaGalaxy.Network.Packets.NotifyItemPacket;
using static Archipelago.Patch;

namespace ArchipelaGalaxy.Network;

class GameClient
{
    public class Sender
    {
        public GameClient gameClient;
        public Queue<ToGamePacket> packets = [];
        public bool sendFromQueue;
        public Thread senderThread;
        public Queue<NotifyEntry> notifyEntries = [];
        public Thread notifyThread;

        public Sender (GameClient gameClient)
        {
            this.gameClient = gameClient;
            this.senderThread = new Thread(new ThreadStart(() => SendPackets()));
            this.notifyThread = new Thread(new ThreadStart(() => SendNotifyPackets()));
            this.sendFromQueue = false;
        }

        private bool IsEnableToSend = true;
        public bool SendData (ToGamePacket packet)
        {
            IsEnableToSend = false;
            try
            {
                if (packet.data == null)
                {
                    Console.WriteLine($"Error while sending packet: Packet of type {packet.type} is uninitialized");
                    return false;
                }
                if (gameClient.client is null)
                {
                    return false;
                }

                StreamUtil.PushEndianBig();
                var strm = gameClient.client.GetStream();
                strm.WriteUInt32((uint)packet.type);
                strm.WriteUInt32((uint)packet.data.Length);
                strm.Write(packet.data, 0, packet.data.Length);

                return true;
            }
            catch (Exception e)
            {
                _ = ErrorWindowHelper.ShowError("Sending Data to Game failed", $"Sending a packet of type {packet.type} failed with the following message:\n\n{e.Message}");
                sendFromQueue = false;
                return false;
            }
            finally
            {
                IsEnableToSend = true;
            }
        }

        public void SendPackets ()
        {
            while (true)
            {
                if (!gameClient.client.Connected || !sendFromQueue || packets.Count == 0)
                {
                    continue;
                }
                ToGamePacket packet = packets.Peek();
                while (!IsEnableToSend);
                if (SendData(packet))
                {
                    packets.Dequeue();
                }
                // Thread.Sleep(100);
            }
        }

        public void SendNotifyPackets ()
        {
            while (true)
            {
                if (!gameClient.client.Connected || !sendFromQueue || notifyEntries.Count == 0 || packets.Count > 0)
                {
                    continue;
                }
                NotifyEntry entry = notifyEntries.Peek();
                Console.WriteLine($"Got a hit: {entry.itemName}");
                NotifyItemPacket packet = new();
                packet.Init(entry, notifyEntries.Count - 1);
                while (!IsEnableToSend);
                if (SendData(packet))
                {
                    notifyEntries.Dequeue();
                }
                Thread.Sleep(5000);
            }
        }
    }
    public class Receiver
    {
        public Receiver (GameClient gameClient)
        {
            this.gameClient = gameClient;
            listener = new(this);
        }
        public GameClient gameClient;
        public class ListenerThread
        {
            ~ListenerThread ()
            {
                Stop();
            }
            public GameClient.Receiver receiver;
            public TcpListener? server;
            public Thread listenerThread;
            public IPAddress addr;
            public int port;
            public readonly int[] PossiblePorts = [20102, 20071, new Random().Next(1, 65535), new Random().Next(1, 65535), new Random().Next(1, 65535)];
            public ListenerThread (GameClient.Receiver receiver)
            {
                this.receiver = receiver;
                this.addr = NetworkHelper.GetLocalIP()!;

                int? foundPort = null;
                foreach (int cur in PossiblePorts)
                {
                    try
                    {
                        server = new TcpListener(this.addr, cur);
                        server.Start();
                        foundPort = cur;
                        this.port = cur;
                        break;
                    }
                    catch (SocketException)
                    {
                        continue;
                    }
                }

                listenerThread = new Thread(new ThreadStart(() => Run()));
            }
            public async Task<bool> Start ()
            {
                try
                {
                    server!.Start();
                    listenerThread.Start();
                    MainWindowHelper.SetPort(port);
                    return true;
                }
                catch (Exception e)
                {
                    await ErrorWindowHelper.ShowError("Error while connecting to Game", e.Message, true);
                    return false;
                }
            }
            public void Stop ()
            {
                receiver.gameClient.client?.Close();
                server!.Stop();
            }
            public async void Run ()
            {
                while (true)
                {
                    try {
                        server!.Start();
                        receiver.gameClient.client = server.AcceptTcpClient();
                        receiver.gameClient.sender.sendFromQueue = false;
                        if (!receiver.gameClient.sender.senderThread.IsAlive)
                        {
                            receiver.gameClient.sender.senderThread.Start();
                        }
                        if (!receiver.gameClient.sender.notifyThread.IsAlive)
                        {
                            receiver.gameClient.sender.notifyThread.Start();
                        }
                        while (true)
                        {
                            var strm = receiver.gameClient.client.GetStream();
                            byte[] packetType = new byte[4];
                            strm.ReadExactly(packetType, 0, 4);
                            byte[] packetSize = new byte[4];
                            strm.ReadExactly(packetSize, 0, 4);

                            var type = (FromGamePacket.PacketType)BinaryPrimitives.ReadUInt32BigEndian(packetType);
                            int size = BinaryPrimitives.ReadInt32BigEndian(packetSize);

                            byte[] packet = new byte[size];
                            strm.ReadExactly(packet, 0, size);

                            await receiver.ReceivePacket(type, (uint)size, packet);
                        }
                    } 
                    catch (Exception e) when (e is SocketException || e is IOException || e is EndOfStreamException)
                    {
                        Console.WriteLine(e);
                        _ = ErrorWindowHelper.ShowError("Connection with Game closed", "The connection with the game was closed.\nTry reconnecting.");
                        receiver.gameClient.sender.sendFromQueue = false;
                        MainWindowHelper.DisconnectDolphin();
                        MainWindowHelper.DisconnectRiivolution();
                    }
                }
            }
        }
        public ListenerThread listener;

        public async Task ReceivePacket (FromGamePacket.PacketType packetType, uint size, byte[] data)
        {
            switch (packetType)
            {
                case FromGamePacket.PacketType.InitVersion:
                    gameClient.sender.sendFromQueue = false;
                    uint version = BinaryPrimitives.ReadUInt32BigEndian(data);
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
                    var packet = new InitPacket();
                    await packet.Init();
                    //gameClient.sender.packets.Enqueue(packet);
                    gameClient.sender.SendData(packet);
                    break;
                case FromGamePacket.PacketType.Ready:
                    if (Archipelago.Config.sInstance is null)
                    {
                        var patch = await Dispatcher.UIThread.InvokeAsync(Archipelago.Patch.OpenPatch);
                        if (patch is null) 
                            return;
                    }
                    if (
                        size == 5
                        && data[1] == 1   // Config
                        && data[2] == 1   // StarBlock
                        && data[3] == Archipelago.Config.sInstance.music_rando
                        && data[4] == (Archipelago.Config.sInstance.galaxy_shuffle.Length > 0 ? 1 : 0)
                    ) {
                        Console.WriteLine("Init successful!");
                        gameClient.sender.sendFromQueue = true;
                        if (data[0] == 1)
                        {
                            MainWindowHelper.ConnectDolphin();
                        }
                        else
                        {
                            MainWindowHelper.ConnectRiivolution();
                        }
                    } else {
                        Console.WriteLine("Init error!");
                        Console.Write("Got data: ");
                        foreach (byte pbyte in data)
                        {
                            Console.Write(pbyte + " ");
                        }
                        // Notify error
                    }
                    break;
                case FromGamePacket.PacketType.GotLocation:
                    ArchipelagoClient.SendLocation(BinaryPrimitives.ReadUInt32BigEndian(data));
                    break;
                case FromGamePacket.PacketType.SendDeath:
                    ArchipelagoClient.SendDeath();
                    break;
                case FromGamePacket.PacketType.ZoneChange:
                    ArchipelagoClient.SendZoneUpdate(BinaryPrimitives.ReadUInt32BigEndian(data));
                    break;
            }
        }
    }

    public static GameClient? sInstance;

    TcpClient? client;
    public uint expectedGameVersion;

    public Sender sender;
    public Receiver receiver;

    public GameClient (uint expectedGameVersion)
    {
        this.expectedGameVersion = expectedGameVersion;
        this.receiver = new Receiver(this);
        this.sender = new Sender(this);
        sInstance = this;
        NetworkHelper.GameClient = this;
    }

    public async Task Start ()
    {
        await receiver.listener.Start();
    }
    public void Close ()
    {
        receiver.listener.Stop();
    }
}