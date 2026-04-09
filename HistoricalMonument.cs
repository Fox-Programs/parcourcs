using System;

namespace CSharpDiscovery.Quest03
{
    public class HistoricalMonument : PointOfInterest
    {
        public int BuildYear { get; set; }

        public HistoricalMonument() : base() {}
        
        public HistoricalMonument(string Name, double Latitude, double Longitude, int BuildYear)
        {
            this.Latitude = Latitude;
            this.Longitude = Longitude;
            this.Name = Name;
            this.BuildYear = BuildYear;
        }

        public override string ToString()
        {
            return String.Format("{0} is a historical monument built in {1}", Name,  BuildYear);
        }
        
    }
}