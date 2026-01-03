namespace SaveConverterCSharp;

public static class SaveExtractor
{
    public static byte[] ExtractRawSave(byte[] container, SaveType type)
    {
        ArgumentNullException.ThrowIfNull(container);

        var (offset, length) = type switch
        {
            SaveType.Eeprom64Kbit => (0x20000, 0x2000),
            SaveType.Eeprom4Kbit  => (0x20000, 0x200),
            SaveType.Flash512Kbit => (0x00000, 0x10000),
            SaveType.Flash1Mbit   => (0x00000, 0x20000),
            SaveType.Unknown => throw new InvalidOperationException("Unknown or unsupported save type."),
            _ => throw new InvalidOperationException("Unknown or unsupported save type.")
        };

        if (offset + length > container.Length)
            throw new ArgumentException("Container buffer is too small for the specified save type.", nameof(container));

        var raw = new byte[length];
        Buffer.BlockCopy(container, offset, raw, 0, length);
        return raw;
    }
}