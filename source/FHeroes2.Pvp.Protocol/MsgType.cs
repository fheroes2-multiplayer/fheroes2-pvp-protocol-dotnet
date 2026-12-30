namespace FHeroes2.Pvp.Protocol;

/// <summary>Message type. Values match <c>MsgType</c> in the C++ library.</summary>
public enum MsgType : byte
{
    CreateRoom = 0x01,
    RoomCreated = 0x02,
    JoinRoom = 0x03,
    GameStart = 0x04,
    Error = 0xFF,
}
