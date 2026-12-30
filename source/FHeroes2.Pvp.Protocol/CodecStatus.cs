namespace FHeroes2.Pvp.Protocol;

/// <summary>Codec result. Values match <c>FHEROES2_PVP_*</c> in <c>c_api.h</c>.</summary>
public enum CodecStatus
{
    Ok = 0,
    InvalidArgument = 1,

    /// <summary>The output does not fit, or fewer bytes than a header were received.</summary>
    BufferTooSmall = 2,
    PayloadTooLarge = 3,
    UnknownType = 4,
}
