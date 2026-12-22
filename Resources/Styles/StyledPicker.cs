using System;
using System.Collections.Generic;
using System.Text;

namespace FmtMauiBallistic.Resources.Styles
{
    public class StyledPicker : Picker
    {
        public static readonly BindableProperty UnderlineColorProperty =
            BindableProperty.Create(
                propertyName: nameof(UnderlineColor),
                returnType: typeof(Color),
                declaringType: typeof(StyledPicker),
                defaultValue: Colors.Transparent);

        public Color UnderlineColor
        {
            get => (Color)GetValue(UnderlineColorProperty);
            set => SetValue(UnderlineColorProperty, value);
        }
    }

    public class StyledDatePicker : DatePicker
    {
        public static readonly BindableProperty UnderlineColorProperty =
            BindableProperty.Create(
                propertyName: nameof(UnderlineColor),
                returnType: typeof(Color),
                declaringType: typeof(StyledPicker),
                defaultValue: Colors.Transparent);

        public Color UnderlineColor
        {
            get => (Color)GetValue(UnderlineColorProperty);
            set => SetValue(UnderlineColorProperty, value);
        }
    }
}
