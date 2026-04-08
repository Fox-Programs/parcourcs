using System;
using System.Linq;
using System.Collections.Generic;

namespace CSharpDiscovery.Quest02
{
    public class SecretSanta_Exercice
    {
        public static Dictionary<string,string> SecretSantaDraw(HashSet<string> people)
        {
            string[] tabBase = people.ToArray();
            var dict = new Dictionary<string, string>();
            
            var tab1 = Shuffle(tabBase);
            var tab2 = Shuffle(tabBase);

            for (int i = 0; i < tab1.Length; i++)
            {
                dict[tab1[i]] = tab2[i];
            }
            
            return dict;
        }

        public static string[] Shuffle(string[] input)
        {
            return input.OrderBy(x => Random.Shared.Next()).ToArray();
        }
    }
}