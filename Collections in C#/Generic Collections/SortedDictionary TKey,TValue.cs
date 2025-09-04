using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Generic_Collections
{
    internal class SortedDictionary_TKey_TValue
    {
        // Features :
        // 1. Sorted Order
        // 2. Key-Value Pairing
        // 3. Fast Lookups
        // 4. Dynamic Sizing
        // 5. Type-Safe
        // Disadvantages :
        // 1. Memory Overhead
        // 2. No Duplicate Keys
        // Use Cases :
        // 1. Sorted Data Storage
        // 2. Range Queries
        // 3. Caching
        // 4. Configuration Settings
        // 5. Indexing Data
        // 6. Grouping Data
        // Ex :
        public SortedDictionary_TKey_TValue()
        {
            SortedDictionary<int, string> sortedDict = new SortedDictionary<int, string>();
            sortedDict.Add(3, "Three");
            sortedDict.Add(1, "One");
            sortedDict.Add(2, "Two");

            foreach (var item in sortedDict)
            {
                Console.WriteLine($"{item.Key}: {item.Value}");
            }
            // حذف
            sortedDict.Remove(2);
            Console.WriteLine("After Removal:");
            foreach (var item in sortedDict)
            {
                Console.WriteLine($"{item.Key}: {item.Value}");
            }
          
            Console.WriteLine("Contains Key 1: " + sortedDict.ContainsKey(1));
            Console.WriteLine("Contains Value 'Three': " + sortedDict.ContainsValue("Three"));
            
            Console.WriteLine("Count: " + sortedDict.Count);
           
            sortedDict.Clear();
       
            Console.WriteLine("Count after Clear: " + sortedDict.Count);
            





        }


    }
}
