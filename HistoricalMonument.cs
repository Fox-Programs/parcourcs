namespace CSharpDiscovery.Quest03
{
    public class HistoricalMonument : PointOfInterest
    {
        public int BuildYear { get; set; }

        public HistoricalMonument()
        {

        }

        public HistoricalMonument(string Name, double Latitude, double Longitude, int BuildYear)
        {
            Latitude = Latitude;
            Longitude = Longitude;
            Name = Name;
            this.BuildYear = BuildYear;
        }

        public override string ToString()
        {
            return String.Format("{0} is a historical monument built in {1}", Name,  BuildYear);
        }
        
    }
}