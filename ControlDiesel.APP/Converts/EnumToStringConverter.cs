using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControlDiesel.APP.Models; 


namespace ControlDiesel.APP.Converts
{
    public class EnumToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value?.ToString() ?? string.Empty;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string s
                && Enum.TryParse(typeof(TankType), s, out var result))
                return result;
            return TankType.Principal;
        }
    }
}
