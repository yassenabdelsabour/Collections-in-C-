using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Generic_Collections
{
    internal class List_T
    {
        // Features :
        // 1. Dynamic Sizing
        // 2. Type-Safe
        // 3. Indexed Access
        // 4. Rich API
        // 5. Performance
        // Disadvantages :
        // 1. Memory Overhead
        // 2. No Fixed Size
        // 3. Slower Insertions/Deletions in Middle
        // Use Cases :
        // 1. Dynamic Data Storage
        // 2. Frequent Additions/Removals
        // 3. Indexed Access Required
        // 4. Type Safety Needed
        // 5. Collections of Objects
        // Ex :
        public List_T()
        {
            List<string> stringList = new List<string>();
            stringList.Add("One");
            stringList.Add("Two");
            stringList.Add("Three");
            foreach (var item in stringList)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("----------");
            // حذف
            stringList.Remove("Two");

            Console.WriteLine("After Removal:");
            foreach (var item in stringList)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("Contains 'One': " + stringList.Contains("One"));

            Console.WriteLine("Count: " + stringList.Count);

            stringList.Clear();

            Console.WriteLine("Count after Clear: " + stringList.Count);

        }






    }
}
