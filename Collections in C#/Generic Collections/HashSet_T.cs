using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Generic_Collections
{
    internal class HashSet_T
    {
        // Features:
        // 1. Uniqueness: HashSet<T> automatically handles duplicate values, ensuring that each element is unique.
        // 2. Performance: HashSet<T> provides O(1) average time complexity for add, remove, and contains operations.
        // 3. Set Operations: HashSet<T> supports standard set operations like union, intersection, and difference.
        // 4. Generic: HashSet<T> is a generic collection, allowing you to define the type of elements it can hold.
        // 5. No Order: HashSet<T> does not maintain the order of elements, as it is based on hashing.
        // Disadvantages:
        // 1. Memory Overhead: HashSet<T> may use more memory than other collections due to its internal structure.
        // 2. No Indexing: HashSet<T> does not support indexing, so you cannot access elements by their position.
        // 3. Unordered: The lack of order may be a disadvantage if you need to maintain the sequence of elements.
        // 4. Requires Hash Function: The performance of HashSet<T> relies on a good hash function for the type of elements it contains.
        // Use Cases:
        // 1. When you need to store a collection of unique items and want to ensure no duplicates.
        // 2. When you need fast lookups, additions, and deletions of items.
        // 3. When performing set operations like union, intersection, or difference between collections.
        // 4. When the order of elements is not important, and you want to focus on membership testing.
        // Ex:
        public HashSet_T() {
            HashSet<int> numbers = new HashSet<int> { 1, 2, 3, 4, 5 };
            numbers.Add(3); 
            numbers.Add(6); 
            Console.WriteLine("HashSet contains 3: " + numbers.Contains(3)); // True
            Console.WriteLine("HashSet contains 6: " + numbers.Contains(6)); // True
            numbers.Remove(2); // Remove element
            Console.WriteLine("HashSet after removing 2:");
            foreach (var number in numbers)
            {
                Console.WriteLine(number);
            }
            HashSet<int> otherNumbers = new HashSet<int> { 4, 5, 6, 7, 8 };
            // Union
            HashSet<int> union = new HashSet<int>(numbers);
            union.UnionWith(otherNumbers);
            Console.WriteLine("Union:");
            foreach (var number in union)
            {
                Console.WriteLine(number);
            }
            // Intersection
            HashSet<int> intersection = new HashSet<int>(numbers);
            intersection.IntersectWith(otherNumbers);
            Console.WriteLine("Intersection:");
            foreach (var number in intersection)
            {
                Console.WriteLine(number);
            }
            // Difference
            HashSet<int> difference = new HashSet<int>(numbers);
            difference.ExceptWith(otherNumbers);
            Console.WriteLine("Difference:");
            foreach (var number in difference)
            {
                Console.WriteLine(number);
            }
        }
        
        






    }
}
