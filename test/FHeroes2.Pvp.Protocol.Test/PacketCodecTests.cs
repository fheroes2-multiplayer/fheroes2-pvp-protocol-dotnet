namespace FHeroes2.Pvp.Protocol.Test;

public class PacketCodecTests
{
    [Fact]
    public void ConstantsComeFromNativeLibrary()
    {
        Assert.Equal(1, PacketCodec.ProtocolVersion);
        Assert.Equal(5, PacketCodec.HeaderSize);
        Assert.Equal(4096, PacketCodec.MaxPayloadSize);
    }

    [Fact]
    public void EncodeWritesBigEndianFrame()
    {
        Assert.Equal([0, 0, 0, 4, 0x03, .. "A9F2"u8], PacketCodec.Encode(MsgType.JoinRoom, "A9F2"u8));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(4096)]
    public void HeaderRoundTripsForEveryType(int length)
    {
        foreach (var type in Enum.GetValues<MsgType>())
        {
            var frame = PacketCodec.Encode(type, new byte[length]);
            Assert.Equal(CodecStatus.Ok, PacketCodec.DecodeHeader(frame, out var header));
            Assert.Equal(new PacketHeader(length, type), header);
        }
    }

    [Fact]
    public void EncodeRejectsInvalidInput()
    {
        var buffer = new byte[8192];
        Assert.Equal(CodecStatus.PayloadTooLarge, PacketCodec.Encode(MsgType.JoinRoom, new byte[4097], buffer, out _));
        Assert.Equal(CodecStatus.UnknownType, PacketCodec.Encode((MsgType)0x05, [], buffer, out _));
        Assert.Equal(CodecStatus.BufferTooSmall, PacketCodec.Encode(MsgType.JoinRoom, [1], new byte[5], out var written));
        Assert.Equal(CodecStatus.BufferTooSmall, PacketCodec.Encode(MsgType.JoinRoom, [], [], out _));
        Assert.Equal(0, written);
        Assert.Throws<ArgumentException>(() => PacketCodec.Encode(MsgType.JoinRoom, new byte[4097]));
        Assert.Throws<ArgumentException>(() => PacketCodec.Encode((MsgType)0x05));
    }

    [Theory]
    [InlineData(new byte[0], CodecStatus.BufferTooSmall)]
    [InlineData(new byte[] { 0, 0, 0, 0 }, CodecStatus.BufferTooSmall)]
    [InlineData(new byte[] { 0, 0, 0x10, 0x01, 0x03 }, CodecStatus.PayloadTooLarge)]
    [InlineData(new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0x03 }, CodecStatus.PayloadTooLarge)]
    [InlineData(new byte[] { 0, 0, 0, 0, 0x05 }, CodecStatus.UnknownType)]
    public void DecodeRejectsInvalidHeader(byte[] data, CodecStatus expected)
    {
        Assert.Equal(expected, PacketCodec.DecodeHeader(data, out var header));
        Assert.Equal(default, header);
    }
}
