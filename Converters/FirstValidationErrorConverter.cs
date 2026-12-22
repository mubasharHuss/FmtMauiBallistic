using System.Globalization;

namespace FmtMauiBallistic.Converters
{
    public class FirstValidationErrorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            try
            {
                if (value == null) return string.Empty;

                ICollection<string> errors = value as ICollection<string>;
                return errors != null && errors.Count > 0 ? errors.ElementAt(0) : string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null) return string.Empty;

            ICollection<string> errors = value as ICollection<string>;
            return errors != null && errors.Count > 0 ? errors.ElementAt(0) : string.Empty;
        }
    }
}
