using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Specialized_Collections
{
    internal class StringCollection
    {
        //Features:
        //1. Type-Safe: StringCollection is specifically designed to hold strings, ensuring type safety.
        //2. Dynamic Sizing: It can dynamically resize itself to accommodate more strings as needed.
        //3. Easy to Use: Provides a simple API for adding, removing, and accessing strings.
        //4. Supports Common Collection Interfaces: Implements interfaces like IList, ICollection, and IEnumerable.
        //5. Integration with Other .NET Components: Works well with other .NET components that expect collections of strings.
        //6. Case Sensitivity: StringCollection is case-sensitive, meaning "hello" and "Hello" are treated as different strings.
        //Disadvantages:
        //1. Limited to Strings: It can only store strings, making it less versatile than other collections.
        //2. Performance: For large collections, operations like searching and sorting may be slower compared to more specialized collections.
        //3. Not Thread-Safe: StringCollection is not inherently thread-safe, so additional synchronization is needed for concurrent access.
        //4. Lack of Advanced Features: It lacks some advanced features found in other collections, such as sorting and searching algorithms.
        //Use Cases:
        //1. Storing Lists of Strings: Ideal for scenarios where you need to maintain a list of strings, such as names, tags, or categories.
        //2. User Input: Useful for collecting and managing user input that consists of strings.
        //3. Configuration Settings: Can be used to store configuration settings or options that are represented as strings.
        //4. Data Binding: Can be used in data binding scenarios where a collection of strings is required.
        //5. Simple Applications: Suitable for simple applications where the overhead of more complex collections is unnecessary.
        // 6. Interoperability: Useful when interacting with APIs or components that specifically require a collection of strings.
        
        //--------------------------------------------------------------------------------------------------------------------
        
        
        //Overall, StringCollection is a specialized collection that is best suited for scenarios where you need to manage a list of strings in a type-safe and straightforward manner. However, for more complex requirements or different data types, other collections may be more appropriate.

        //Ex:
        public StringCollection() {
            System.Collections.Specialized.StringCollection stringCollection = new System.Collections.Specialized.StringCollection();
            // Adding strings to the collection
            stringCollection.Add("Hello");
            stringCollection.Add("World");
            stringCollection.Add("C#");
            // Accessing strings in the collection
            for (int i = 0; i < stringCollection.Count; i++)
            {
                Console.WriteLine(stringCollection[i]);
            }
            // Removing a string from the collection
            stringCollection.Remove("World");
            // Checking if a string exists in the collection
            bool containsHello = stringCollection.Contains("Hello");
            Console.WriteLine($"Contains 'Hello': {containsHello}");
            // Iterating through the collection using foreach
            foreach (string str in stringCollection)
            {
                Console.WriteLine(str);
            }
        }

    }
}
