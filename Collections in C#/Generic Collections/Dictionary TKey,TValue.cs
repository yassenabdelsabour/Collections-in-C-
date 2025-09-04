using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Generic_Collections
{
    internal class Dictionary_TKey_TValue
    {
        // Features :
        // 1. Key-Value Pairing
        // 2. Fast Lookups
        // 3. Dynamic Sizing
        // 4. Type-Safe
        // Disadvantages :
        // 1. Memory Overhead
        // 2. No Duplicate Keys
        // Use Cases :
        // 1. Caching
        // 2. Configuration Settings
        // 3. Indexing Data
        // 4. Grouping Data
        // 5. Fast Lookups
        // Ex :
        public Dictionary_TKey_TValue() { }
        public Dictionary_TKey_TValue(IEnumerable<KeyValuePair<string, string>> collection)
        {
            foreach (var item in collection)
            {
                Console.WriteLine($"{item.Key}: {item.Value}");
            }
        }
        public void Add(string key, string value)
        {
            Console.WriteLine($"{key}: {value}");
        }
        public void Clear()
        {
            Console.WriteLine("Dictionary Cleared");
        }
        public bool ContainsKey(string key)
        {
            return true;
        }
        public bool ContainsValue(string value)
        {
            return true;
        }
        public bool Remove(string key)
        {
            return true;
        }

        

        public int Count
        {
            get { return 0; }

        }
    }
}
