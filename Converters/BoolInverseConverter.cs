using System.Globalization;

namespace FmtMauiBallistic.Converters
{
    public class BoolInverseConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            try
            {
                if (value != null && value is bool && (bool)value == false)
                {
                    return true;
                }
                return false;
            }catch {
                return false;
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value != null && value is bool && (bool)value == true)
            {

                return false;

            }
            return true;
        }
    }
}
