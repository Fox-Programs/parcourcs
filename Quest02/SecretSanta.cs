using System;
using System.Linq;
using System.Collections.Generic;

namespace CSharpDiscovery.Quest02
{
    public class SecretSanta_Exercice
    {
        // Create a single instance of Random to avoid repeated seeding issues
        private static readonly Random _rng = new Random();

        public static Dictionary<string, string> SecretSantaDraw(HashSet<string> people)
        {
            string[] tabBase = people.ToArray();
            var dict = new Dictionary<string, string>();
            
            // Note: In a real Secret Santa, you'd want to ensure 
            // tab1[i] != tab2[i] so people don't pick themselves!
            var tab1 = Shuffle((string[])tabBase.Clone());
            var tab2 = Shuffle((string[])tabBase.Clone());

            for (int i = 0; i < tab1.Length; i++)
            {
                dict[tab1[i]] = tab2[i];
            }
            
            return dict;
        }

        public static string[] Shuffle(string[] input)
        {
            // Use the private _rng instance instead of Random.Shared
            return input.OrderBy(x => _rng.Next()).ToArray();
        }
    }
}