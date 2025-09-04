using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Specialized_Collections
{
    internal class OrderedDictionary
    {
        //Features:
        //1. Maintains Order: Preserves the order of elements based on their insertion sequence.
        //2. Key-Value Pairs: Stores data as key-value pairs, allowing for efficient retrieval based on keys.
        //3. Dynamic Sizing: Automatically resizes as elements are added or removed.
        //4. Non-Generic: Part of the System.Collections.Specialized namespace and is non-generic, meaning it can store any type of object.
        //5. Index Access: Allows access to elements by index as well as by key.
        //6. Supports Null Keys and Values: Can store null as a key or value.
        //7. Implements IDictionary, ICollection, IEnumerable interfaces.
        //Disadvantages:
        //1. Non-Generic: Being non-generic, it lacks type safety, which can lead to runtime errors if not handled carefully.
        //2. Performance: Generally slower than generic collections like Dictionary<TKey, TValue> due to boxing/unboxing and type casting.
        //3. Memory Overhead: May have higher memory overhead compared to other collections due to maintaining order and storing additional metadata.
        //4. Limited Functionality: Lacks some of the advanced features available in generic collections.
        //Use Cases:
        //1. When order of elements matters: Ideal for scenarios where the order of insertion needs to be preserved.
        //2. When working with mixed types: Useful when you need to store different types of objects together.
        //3. Configuration Settings: Often used for storing configuration settings where order is important.
        //4. When you need both key-based and index-based access to elements.
        //5. Suitable for small to medium-sized collections where the overhead of a generic collection is not justified.
        //Ex:
        public static void OrderedDictionaryDemo()
        {
            var orderedDict = new System.Collections.Specialized.OrderedDictionary();
            // Adding elements
            orderedDict.Add("1", "One");
            orderedDict.Add("2", "Two");
            orderedDict.Add("3", "Three");
            // Accessing elements by key
            Console.WriteLine("Key '2': " + orderedDict["2"]);
            // Accessing elements by index
            Console.WriteLine("Element at index 0: " + orderedDict[0]);
            // Iterating through the OrderedDictionary
            foreach (System.Collections.DictionaryEntry entry in orderedDict)
            {
                Console.WriteLine($"Key: {entry.Key}, Value: {entry.Value}");
            }
            // Removing an element
            orderedDict.Remove("2");
            Console.WriteLine("After removing key '2':");
            foreach (System.Collections.DictionaryEntry entry in orderedDict)
            {
                Console.WriteLine($"Key: {entry.Key}, Value: {entry.Value}");
            }
        }
    }
}
