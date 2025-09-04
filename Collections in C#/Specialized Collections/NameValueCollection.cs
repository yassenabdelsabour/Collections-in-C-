using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Specialized_Collections
{
    internal class NameValueCollection
    {
        //Features:
        //1. Key-Value Pair Storage: NameValueCollection stores data as key-value pairs, where each key is a string and can have multiple associated values.
        //2. Multiple Values per Key: Unlike a standard dictionary, NameValueCollection allows multiple values to be associated with a single key.
        //3. Case-Insensitive Keys: By default, the keys in a NameValueCollection are case-insensitive, meaning "Key" and "key" are treated as the same key.
        //4. Ordered Collection: The order of insertion is preserved, allowing for retrieval of values in the order they were added.
        //5. Easy Retrieval: Provides methods to easily retrieve values by key, including methods to get all values associated with a key.
        //6. Integration with Web Applications: Commonly used in ASP.NET applications for handling query strings, form data, and headers.
        //Disadvantages:
        //1. Not Type-Safe: Since it stores values as strings, it lacks type safety, which can lead to runtime errors if the expected type is not a string.
        //2. Performance Overhead: The ability to store multiple values per key and case-insensitive key handling can introduce performance overhead compared to simpler collections like Dictionary.
        //3. Limited Functionality: It lacks some of the advanced features found in more modern collections, such as LINQ support and generic typing.
        //4. Not Thread-Safe: NameValueCollection is not inherently thread-safe, so concurrent access in multi-threaded applications requires additional synchronization.
        //Use Cases:
        //1. Web Development: Frequently used in ASP.NET for managing HTTP request data, such as query strings, form submissions, and headers.
        //2. Configuration Settings: Can be used to store and retrieve configuration settings where multiple values per key are needed.
        //3. Data Parsing: Useful for parsing and storing data from sources like CSV files or other text-based formats where key-value pairs are common.
        //4. Simple Data Storage: Suitable for scenarios where a lightweight, easy-to-use collection is needed for storing string-based key-value pairs with potential multiple values per key.
        //5. Legacy Systems: Often found in older .NET applications, making it relevant for maintaining and updating legacy codebases.
        //6. Prototyping: Useful for quick prototyping and scenarios where the overhead of more complex collections is unnecessary.
        
        //-----------------------------------------------------------------------------------------------------------------
        
        //Overall, NameValueCollection is a specialized collection that excels in scenarios requiring flexible key-value pair storage with multiple values per key, particularly in web development contexts. However, its lack of type safety and performance considerations should be taken into account when choosing it for a specific application.

        //Ex:
        public NameValueCollection() {
            System.Collections.Specialized.NameValueCollection nameValueCollection = new System.Collections.Specialized.NameValueCollection();
            // Adding key-value pairs
            nameValueCollection.Add("Key1", "Value1");
            nameValueCollection.Add("Key1", "Value2"); 
            nameValueCollection.Add("Key2", "Value3");
            // Retrieving values
            string[] valuesForKey1 = nameValueCollection.GetValues("Key1");
            Console.WriteLine("Values for Key1: " + string.Join(", ", valuesForKey1));
            string valueForKey2 = nameValueCollection["Key2"];
            Console.WriteLine("Value for Key2: " + valueForKey2);
            // Iterating through all keys and values
            foreach (string key in nameValueCollection.AllKeys)
            {
                string[] values = nameValueCollection.GetValues(key);
                Console.WriteLine($"Key: {key}, Values: {string.Join(", ", values)}");
            }

        }
    }
}
