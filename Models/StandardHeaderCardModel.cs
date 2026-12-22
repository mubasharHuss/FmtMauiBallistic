namespace FmtMauiBallistic.Models
{
    public class StandardHeaderCardModel
    {
        public string Heading { get; set; }
        public string HeadingSuffix { get; set; } = string.Empty;

        public string PrimaryLabel { get; set; }
        public string PrimaryLabelSuffix { get; set; } = string.Empty;
        public string SecondaryLabel { get; set; }
        public string SecondaryLabelSuffix { get; set; } = string.Empty;
        public ImageSource? SecondaryLabelSuffixImage { get; set; } //for ssas view 
        public string TirtiaryLabel { get; set; }


        public int HeadingFontSize { get; set; } = 24;
        public int HeadingSuffixFontSize { get; set; } = 16;
        public int PrimaryLabelFontSize { get; set; } = 16;
        public int PrimaryLabelSuffixFontSize { get; set; } = 16;
        public int SecondaryLabelSuffixFontSize { get; set; } = 16;
        public int SecondaryLabelFontSize { get; set; } = 16;
        public int TirtiaryLabelFontSize { get; set; } = 12;

        public Color SecondaryLabelColor { get; set; } = (Color)Application.Current!.Resources["WindowBackGroundLightModeColor"];


        public bool HeadingIsVisible { get; set; } = true;
        public bool PrimaryLabelIsVisible { get; set; } = true;
        public bool SecondaryLabelIsVisible { get; set; } = true;
        public bool TirtiaryLabelIsVisible { get; set; } = true;

        public string IconGlyph { get; set; }
        public bool IconGlyphIsVisible { get; set; } = true;

        public bool StatusIndicatorIsVisible { get; set; } = true;
        public Color StatusColor { get; set; } = Colors.Green;
        public ImageSource StatusImage { get; set; }
    }
}
