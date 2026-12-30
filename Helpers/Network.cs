using System.Net;
using ArchipelaGalaxy.Network;

class NetworkHelper
{
	public static ArchipelagoClient? ArchipelagoClient;
    public static GameClient? GameClient;
    public static IPAddress? GetLocalIP ()
    {
        var ips = Dns.GetHostAddresses(Dns.GetHostName());
		foreach (var ip in ips)
		{
			if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip)) 
				return ip;
		}
		return null;
    }
}