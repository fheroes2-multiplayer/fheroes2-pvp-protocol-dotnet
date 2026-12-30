using System.Runtime.InteropServices;

namespace FHeroes2.Pvp.Protocol;

internal static unsafe partial class NativeMethods
{
    private const string Library = "fheroes2_pvp_protocol_native";

    [LibraryImport(Library, EntryPoint = "fheroes2_pvp_protocol_version")]
    internal static partial ushort ProtocolVersion();

    [LibraryImport(Library, EntryPoint = "fheroes2_pvp_header_size")]
    internal static partial uint HeaderSize();

    [LibraryImport(Library, EntryPoint = "fheroes2_pvp_max_payload_size")]
    internal static partial uint MaxPayloadSize();

    [LibraryImport(Library, EntryPoint = "fheroes2_pvp_encode_packet")]
    internal static partial CodecStatus EncodePacket(
        byte type, byte* payload, nuint payloadSize, byte* output, nuint outputSize, out nuint written);

    [LibraryImport(Library, EntryPoint = "fheroes2_pvp_decode_header")]
    internal static partial CodecStatus DecodeHeader(
        byte* data, nuint size, out uint payloadLength, out byte type);
}
