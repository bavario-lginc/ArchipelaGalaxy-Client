using System.IO;
using System.Text;
using Hack.io.Utility;

namespace ArchipelaGalaxy.Network.Packets;
class NotifyItemPacket : ToGamePacket
{
    public enum NotifyType
        {
            Receive,
            Send,
            Self
        };
    public class NotifyEntry
    {
        public required string itemName;
        public required string userName;
        public NotifyType notifyType;
    };

    public NotifyItemPacket ()
    {
        type = (GamePacket.PacketType)PacketType.NotifyItem;
    }
    public bool Init (NotifyEntry entry, int remainingItems)
    {
        StreamUtil.PushEndianBig();
        using MemoryStream msg = new();

        msg.WriteInt32(entry.itemName.Length);
        msg.WriteInt32(entry.userName.Length);
        msg.WriteInt32(remainingItems);
        msg.WriteByte((byte)entry.notifyType);
        
        msg.Write(Encoding.ASCII.GetBytes(entry.itemName));
        msg.Write(Encoding.ASCII.GetBytes(entry.userName));
        
        data = msg.ToArray();
        return true;
    }
}