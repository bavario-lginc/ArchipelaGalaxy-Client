using System;
using System.Net;

class Network
{
    public static ArchipelagoClient? ArchipelagoClient;
    public static Archipelago.Patch? Patch;
    public static GameClient? GameClient;
    public static IPAddress GetLocalIP ()
    {
        return NetworkHelper.GetLocalIP() ?? throw new NullReferenceException("Could not obtain local IP address.");
    }
}