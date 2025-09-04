using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Non_Generic_Collections
{
    internal class Hashtable
    {
        //Features: Hashing.

        // Disadvantages: Do not maintain the arrangement - Casting frequent.

        // Using: Old Lookups (now uses dictionary).

        // Ex :

        public Hashtable(string key, string value)
        {
            System.Collections.Hashtable hashtable = new System.Collections.Hashtable();
            hashtable.Add(key, value);
            foreach (var item in hashtable.Keys)
            {
                Console.WriteLine("Key: " + item + " Value: " + hashtable[item]);
            }
        }

        // Do not maintain the arrangement
        public Hashtable()
        {
            System.Collections.Hashtable hashtable2 = new System.Collections.Hashtable();
            hashtable2.Add("1", "One");
            hashtable2.Add("2", "Two");
            hashtable2.Add("3", "Three");
            hashtable2.Add("4", "Four");
            hashtable2.Add("5", "Five");
            foreach (var item in hashtable2.Keys)
            {
                Console.WriteLine("Key: " + item + " Value: " + hashtable2[item]);
            }




        }
    }
}
