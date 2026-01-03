namespace SaveConverterCSharp;

public static class SavePacker
{
    public static byte[] PackToContainer(byte[] rawSave, SaveType type)
    {
        ArgumentNullException.ThrowIfNull(rawSave);

        var container = new byte[0x22000];
        for (var i = 0; i < container.Length; i++)
            container[i] = 0xFF;

        switch (type)
        {
            case SaveType.Eeprom64Kbit:
                Buffer.BlockCopy(rawSave, 0, container, 0x20000, 0x2000);
                break;

            case SaveType.Eeprom4Kbit:
                Buffer.BlockCopy(rawSave, 0, container, 0x20000, 0x200);
                break;

            case SaveType.Flash512Kbit:
                Buffer.BlockCopy(rawSave, 0, container, 0x00000, 0x10000);
                break;

            case SaveType.Flash1Mbit:
                Buffer.BlockCopy(rawSave, 0, container, 0x00000, 0x20000);
                break;

            case SaveType.Unknown:
            default:
                throw new InvalidOperationException("Unknown or unsupported save type.");
        }

        return container;
    }
}