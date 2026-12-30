namespace FHeroes2.Pvp.Protocol;

public readonly record struct PacketHeader(int PayloadLength, MsgType Type);
