namespace FHeroes2.Pvp.Protocol;

/// <summary>Frame codec implemented by the C++ library.</summary>
public static unsafe class PacketCodec
{
    public static int ProtocolVersion { get; } = NativeMethods.ProtocolVersion();

    public static int HeaderSize { get; } = (int)NativeMethods.HeaderSize();

    public static int MaxPayloadSize { get; } = (int)NativeMethods.MaxPayloadSize();

    /// <summary>Writes a frame of <see cref="HeaderSize"/> + payload bytes to <paramref name="destination"/>.</summary>
    public static CodecStatus Encode(MsgType type, ReadOnlySpan<byte> payload, Span<byte> destination, out int written)
    {
        fixed (byte* source = payload)
        fixed (byte* output = destination)
        {
            var status = NativeMethods.EncodePacket(
                (byte)type, source, (nuint)payload.Length, output, (nuint)destination.Length, out var size);
            written = (int)size;
            return status;
        }
    }

    /// <summary>Returns a new frame.</summary>
    /// <exception cref="ArgumentException">The payload is too large or the type is unknown.</exception>
    public static byte[] Encode(MsgType type, ReadOnlySpan<byte> payload = default)
    {
        if (payload.Length > MaxPayloadSize)
        {
            throw new ArgumentException($"Payload exceeds {MaxPayloadSize} bytes.", nameof(payload));
        }

        var frame = new byte[HeaderSize + payload.Length];
        var status = Encode(type, payload, frame, out _);
        return status == CodecStatus.Ok ? frame : throw new ArgumentException($"Cannot encode packet: {status}.");
    }

    /// <summary>
    /// Reads a frame header. <see cref="CodecStatus.BufferTooSmall"/> means more bytes are needed;
    /// other errors mean the frame is invalid.
    /// </summary>
    public static CodecStatus DecodeHeader(ReadOnlySpan<byte> data, out PacketHeader header)
    {
        fixed (byte* source = data)
        {
            var status = NativeMethods.DecodeHeader(source, (nuint)data.Length, out var length, out var type);
            header = status == CodecStatus.Ok ? new PacketHeader((int)length, (MsgType)type) : default;
            return status;
        }
    }
}
