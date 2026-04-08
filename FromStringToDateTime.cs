using System;
using System.Globalization;

namespace CSharpDiscovery.Quest02
{
    public class FromStringToDateTime_Exercice
    {
        public static DateTime FromStringToDateTime(string dateStr)
        {
            var dateString = dateStr;
            var format = "dd/MM/yyyy HH:mm";
            var provider = new CultureInfo("fr-FR");
            return DateTime.ParseExact(dateString, format, provider);
        }
    }
}