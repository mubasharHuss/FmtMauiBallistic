namespace FmtMauiBallistic.Models
{
    public class AssetPositionMessageModel
    {
        public Guid AssetGuid { get; set; }
        public string AssetName { get; set; }
        public int AssetMaxSpeed { get; set; }
        public short PositionMessageType { get; set; } // SSAS Alert, Rest, Test, ExternalPowerOff
        public string PositionMessageTypeName { get; set; }
        public DateTime MessageUTC { get; set; }
        public string StrMessageUTC { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string LatitudeInDegree { get; set; }
        public string LongitudeInDegree { get; set; }
        public double Speed { get; set; }
        public double AvgSpeed { get; set; }
        public double DistanceMovedInNM { get; set; }
        public int? CourseOverGround { get; set; }
        public short? TrueHeading { get; set; }
        public int NetworkType { get; set; }
        public string NetworkTypeDisplayName { get; set; }
        public int ReturnMessageIndex { get; set; }
    }
}
