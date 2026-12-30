using System.IO;
using Hack.io.Utility;

namespace ArchipelaGalaxy.Network.Packets;
class DeathLinkPacket : ToGamePacket
{
    public DeathLinkPacket ()
    {
        type = (GamePacket.PacketType)PacketType.DeathLink;
    }

    public bool Init ()
    {
        data = [];
        return true;
    }
}