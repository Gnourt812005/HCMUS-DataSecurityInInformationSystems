using System.Globalization;

namespace oracle_access_control.Converters;

public class StatusToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var status = value?.ToString();
        return status switch
        {
            "OPEN" => Colors.Green,
            "LOCKED" => Colors.Red,
            "EXPIRED" => Colors.Orange,
            "LOCKED & EXPIRED" => Colors.Violet,
            _ => Colors.Gray
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}