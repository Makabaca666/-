using Avalonia.Data.Converters;

namespace DailyPoetryA.Converters;

public static class StringConverters
{
    public static readonly IValueConverter IsNullOrEmpty =
        new FuncValueConverter<string, bool>(string.IsNullOrEmpty);
        
    public static readonly IValueConverter IsNotNullOrEmpty =
        new FuncValueConverter<string, bool>(s => !string.IsNullOrEmpty(s));
}