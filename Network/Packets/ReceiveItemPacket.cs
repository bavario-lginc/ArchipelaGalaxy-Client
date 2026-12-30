using System.IO;
using Hack.io.Utility;

namespace ArchipelaGalaxy.Network.Packets;
class ReceiveItemPacket : ToGamePacket
{
    public ReceiveItemPacket ()
    {
        type = (GamePacket.PacketType)PacketType.ReceiveItem;
    }

    public bool Init (uint itemId)
    {
        StreamUtil.PushEndianBig();
        using MemoryStream msg = new();
        msg.WriteUInt32(itemId);
        data = msg.ToArray();
        return true;
    }
}