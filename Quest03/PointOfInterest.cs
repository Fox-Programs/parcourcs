using System;

namespace CSharpDiscovery.Quest03
{
    public class PointOfInterest
    {
        public double Latitude{get;set;}
        public double Longitude{get;set;}
        public string Name{get;set;}
        public static string GoogleMapsUrlTemplate { get; } = "https://www.google.com/maps/place/{0}/@{1},{2},15z/";

        public PointOfInterest()
        {
            Name = "Bordeaux Ynov Campus";
            Latitude = 44.854186;
            Longitude = -0.5663056;
        }
        
        public PointOfInterest(string _Name, double _Latitude, double _Longitude)
        {
            Name = _Name;
            Latitude = _Latitude;
            Longitude = _Longitude;
        }

        public string GetGoogleMapsUrl()
        {
            string formatName = Name.Replace(" ", "+");
            return string.Format(GoogleMapsUrlTemplate, formatName, Latitude, Longitude);
        }

        public override string ToString()
        {
            return string.Format("{0} (Lat={1}, Long={2})",  Name, Latitude, Longitude);
        }
        
        public int GetDistance(PointOfInterest other)
        {
            return (int)(Distance(this.Latitude, this.Longitude, other.Latitude, other.Longitude));
        }

        public static int GetDistance(PointOfInterest p1, PointOfInterest p2)
        {
            return (int)(Distance(p1.Latitude, p1.Longitude, p2.Latitude, p2.Longitude));
        }
        
        public static double Distance(double lat1, double lon1, double lat2, double lon2)
        {
            double rlat1 = Math.PI*lat1/180;
            double rlat2 = Math.PI*lat2/180;
            double theta = lon1 - lon2;
            double rtheta = Math.PI*theta/180;
            double dist =
                Math.Sin(rlat1)*Math.Sin(rlat2) + Math.Cos(rlat1)*
                Math.Cos(rlat2)*Math.Cos(rtheta);
            dist = Math.Acos(dist);
            dist = dist*180/Math.PI;
            dist = dist*60*1.1515;
            double result = Math.Round( dist*1.609344, MidpointRounding.AwayFromZero);
            return (int)result;
        }
    }
}