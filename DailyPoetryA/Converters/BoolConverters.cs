using Avalonia.Data.Converters;

namespace DailyPoetryA.Converters;

public static class BoolConverters
{
    public static readonly IValueConverter Not =
        new FuncValueConverter<bool, bool>(b => !b);
}