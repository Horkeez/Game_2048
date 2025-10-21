public static class TileStyle
{
    public const int EmptyTileValue = 0;

    public static readonly Color EmptyTileColor = Color.FromArgb(204, 192, 179);

    private static readonly Dictionary<int, Color> TileColors = new Dictionary<int, Color>
    {
        { EmptyTileValue, EmptyTileColor },
        { 2, Color.FromArgb(238, 228, 218) },
        { 4, Color.FromArgb(237, 224, 200) },
        { 8, Color.FromArgb(242, 177, 121) },
        { 16, Color.FromArgb(245, 149, 99) },
        { 32, Color.FromArgb(246, 124, 95) },
        { 64, Color.FromArgb(246, 94, 59) },
        { 128, Color.FromArgb(237, 207, 114) },
        { 256, Color.FromArgb(237, 204, 97) },
        { 512, Color.FromArgb(237, 200, 80) },
        { 1024, Color.FromArgb(237, 197, 63) },
        { 2048, Color.FromArgb(237, 194, 46) }
    };

    public static Color GetColorForValue(int value)
    {
        if (TileColors.ContainsKey(value))
            return TileColors[value];

        return Color.FromArgb(60, 58, 50);
    }

    public static float GetFontSizeForValue(int value)
    {
        if (value == EmptyTileValue)
            return 0.0F;

        string valueStr = value.ToString();
        int length = valueStr.Length;

        switch (length)
        {
            case 1:
            case 2: return 20.0F;
            case 3: return 16.0F;
            case 4: return 13.0F;
            default: return 10.0F;
        }
    }

    public static Color GetTextColorForValue(int value)
    {
        if (value == EmptyTileValue)
            return Color.Transparent;

        if (value <= 4)
            return Color.FromArgb(119, 110, 101);

        return Color.White;
    }
}