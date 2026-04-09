using System;

namespace CSharpDiscovery.Quest02
{
    public class ContainsThisValue_Exercice
    {
        public static bool ContainsThisValue(int[] tab, int value)
        {
            if (tab == null || value == null)
            {
                return false;
            }
            return Array.BinarySearch(tab, value) > 0;
        }
    }
}