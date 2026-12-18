using System.Net;

class NetworkHelper
{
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