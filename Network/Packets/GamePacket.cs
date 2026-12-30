namespace ArchipelaGalaxy.Network.Packets;
public abstract class GamePacket
{
    public enum PacketType;

    public PacketType type;
    public byte[]? data = null;
};


public abstract class ToGamePacket : GamePacket
{
    public new enum PacketType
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
};

public abstract class FromGamePacket : GamePacket
{
    public new enum PacketType
    {
        InitVersion,
        Ready,
        GotLocation,
        SendDeath,
        ZoneChange
    };
};