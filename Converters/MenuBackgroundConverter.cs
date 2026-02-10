using System.Globalization;

namespace oracle_access_control.Converters
{
    public class MenuBackgroundConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string selectedMenu && parameter is string menuItem)
            {
                return selectedMenu == menuItem 
                    ? Color.FromArgb("#0066cc") 
                    : Color.FromArgb("#2d2d2d");
            }
            return Color.FromArgb("#2d2d2d");
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
