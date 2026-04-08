using System;
using System.Collections.Generic;

namespace CSharpDiscovery.Quest02
{
    public class ContainsThisValue_Exercice
    {
        public static bool ContainsThisValue(int[] tab, int value)
        {
            List<int> list = tab.ToList();
            return list.Contains(value);
        }
    }
}