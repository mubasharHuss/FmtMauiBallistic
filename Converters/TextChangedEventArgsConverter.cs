using System.Globalization;

namespace FmtMauiBallistic.Converters
{
    public class TextChangedEventArgsConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value != null && value is TextChangedEventArgs)
            {

                var eventArgs = value as TextChangedEventArgs;
                if (eventArgs != null)
                {
                    return eventArgs.NewTextValue;
                }
            }
            return string.Empty;
           
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return string.Empty;
        }
    }
}
