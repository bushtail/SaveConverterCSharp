namespace SaveConverterCSharp;

public static class SaveDetector
{
    public static SaveType DetectSaveType(byte[] data)
    {
        ArgumentNullException.ThrowIfNull(data);

        var size = data.Length;

        return size switch
        {
            0x200 => SaveType.Eeprom4Kbit,
            0x2000 => SaveType.Eeprom64Kbit,
            0x10000 => SaveType.Flash512Kbit,
            0x20000 => SaveType.Flash1Mbit,
            0x22000 when SectionHasData(data, 0x00000, 0x10000) 
                         && !SectionHasData(data, 0x10000, 0x10000) => SaveType.Flash512Kbit,
            0x22000 when SectionHasData(data, 0x00000, 0x20000) => SaveType.Flash1Mbit,
            0x22000 when SectionHasData(data, 0x20000, 0x200) 
                         && !SectionHasData(data, 0x20200, 0x1FE00) => SaveType.Eeprom4Kbit,
            0x22000 when SectionHasData(data, 0x20000, 0x2000) => SaveType.Eeprom64Kbit,
            _ => SaveType.Unknown
        };
    }
    
    private static bool SectionHasData(byte[] data, int offset, int length)
    {
        if (offset < 0 || length < 0 || offset + length > data.Length)
            throw new ArgumentOutOfRangeException(nameof(offset), "Section outside buffer bounds.");

        for (var i = 0; i < length; i++)
        {
            if (data[offset + i] != 0xFF)
                return true;
        }

        return false;
    }
}
