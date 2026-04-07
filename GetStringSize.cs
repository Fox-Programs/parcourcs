using System;

namespace CSharpDiscovery.Quest01
{
    public class GetStringSize_Exercice
    {
        public static int GetStringSize(string str)
        {
            if (String.IsNullOrEmpty(str))
            {
                return 0;
            }
            return str.Length;
        }
    }
}