using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Generic_Collections
{
    internal class SortedList_TKey_TValue
    {
        // Features:
        // 1.Automatically arranged according to the key
        // 2.Provides fast lookups, retrievals, and updates based on keys
        // 3.Keys must be unique
        // 4.Can be accessed by key or index
        // 5. Implements IDictionary and ICollection interfaces
        // 6.Provides methods for adding, removing, and searching for elements
        // 7.Provides properties to get the count of elements, keys, and values
        // 8.Provides a way to get a range of elements based on keys
        // 9.Provides a way to get a view of the keys or values in the sorted order
        // 10.Provides a way to get a view of the elements in the sorted order
        // Disadvantages :
        // 1.Slower than Dictionary<TKey, TValue> for large datasets due to maintaining order
        // 2.Keys must be comparable, which may require implementing IComparable or providing a custom comparer
        // 3.Not suitable for scenarios where frequent insertions and deletions are required, as it may require reordering
        // Use Cases:
        // 1.When you need a collection of key-value pairs that are automatically sorted by key
        // 2.When you need to perform range queries based on keys
        // 3.When you need to maintain a collection of elements in a specific order based on keys
        // 4.When you need to access elements by index as well as by key
        // 5.When you need to ensure that keys are unique and sorted
        // 6.When you need to implement a priority queue or a sorted set
        // 7.When you need to maintain a collection of elements that need to be displayed in a sorted order, such as in a UI
        // 8.When you need to implement a leaderboard or a ranking system
        // 9.When you need to implement a caching mechanism that requires sorted access to elements
        // Ex :
        public SortedList_TKey_TValue()
        {
            SortedList<int, string> sortedList = new SortedList<int, string>();
            sortedList.Add(3, "Three");
            sortedList.Add(1, "One");
            sortedList.Add(2, "Two");
            Console.WriteLine("SortedList contents (automatically sorted by key):");
            foreach (var kvp in sortedList)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
            }
            // Accessing by key
            Console.WriteLine($"Value for key 2: {sortedList[2]}");
            // Accessing by index
            Console.WriteLine($"Key at index 0: {sortedList.Keys[0]}, Value: {sortedList.Values[0]}");
            // Removing an element
            sortedList.Remove(1);
            Console.WriteLine("After removing key 1:");
            foreach (var kvp in sortedList)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
            }

        }
    }
}
