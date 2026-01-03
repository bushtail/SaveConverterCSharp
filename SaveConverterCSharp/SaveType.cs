namespace SaveConverterCSharp;

public enum SaveType
{
    Eeprom4Kbit = 0,
    Eeprom64Kbit = 1,
    Flash512Kbit = 2,
    Flash1Mbit = 3,
    Unknown = 4
}

public static class SaveTypeExtensions
{
    public static string ToFriendlyString(this SaveType type)
    {
        return type switch
        {
            SaveType.Eeprom4Kbit => "EEPROM 4kbit", SaveType.Eeprom64Kbit => "EEPROM 64kbit",
            SaveType.Flash512Kbit => "FLASH 512kbit", SaveType.Flash1Mbit => "FLASH 1MBit", _ => "Unknown type"
        };
    }
}