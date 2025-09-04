using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Generic_Collections
{
    internal class SortedSet_T
    {
        // Features:
        // 1. SortedSet<T> is a collection that maintains its elements in sorted order.
        // 2. It does not allow duplicate elements.
        // 3. It provides efficient operations for adding, removing, and searching elements.
        // 4. It implements the ISet<T> interface, which provides set operations like union, intersection, and difference.
        // 5. It is implemented as a balanced binary search tree (specifically, a red-black tree), which ensures O(log n) time complexity for most operations.
        // Disadvantages:
        // 1. SortedSet<T> may have higher memory overhead compared to other collections like List<T> or HashSet<T> due to its tree structure.
        // 2. It may not be as fast as HashSet<T> for certain operations, such as checking for the existence of an element, which is O(1) in HashSet<T>.
        // 3. The elements must be comparable, either by implementing IComparable<T> or by providing a custom IComparer<T>.
        // Use Cases:
        // 1. When you need a collection of unique elements that are automatically sorted.
        // 2. When you need to perform set operations like union, intersection, and difference on collections of elements.
        // 3. When you need to maintain a collection of elements in a specific order and require efficient search, insertion, and deletion operations.
        // 4. When you need to ensure that the elements in the collection are always in a sorted state without requiring additional sorting operations.
        // Ex:
        public SortedSet_T() {
            SortedSet<int> sortedSet = new SortedSet<int> { 5, 3, 8, 1, 4 };
            // Adding elements
            sortedSet.Add(2);
            sortedSet.Add(6);
            // Attempting to add a duplicate element (will not be added)
            sortedSet.Add(3);
            // Displaying elements (will be in sorted order)
            Console.WriteLine("SortedSet elements:");
            foreach (var item in sortedSet)
            {
                Console.WriteLine(item);
            }
            // Checking for existence of an element
            Console.WriteLine("Contains 4: " + sortedSet.Contains(4));
            Console.WriteLine("Contains 10: " + sortedSet.Contains(10));
            // Removing an element
            sortedSet.Remove(5);
            Console.WriteLine("After removing 5:");
            foreach (var item in sortedSet)
            {
                Console.WriteLine(item);
            }
            // Set operations
            SortedSet<int> anotherSet = new SortedSet<int> { 4, 5, 6, 7, 8 };
            SortedSet<int> unionSet = new SortedSet<int>(sortedSet);
            unionSet.UnionWith(anotherSet);
            Console.WriteLine("Union of sets:");
            foreach (var item in unionSet)
            {
                Console.WriteLine(item);
            }
            SortedSet<int> intersectionSet = new SortedSet<int>(sortedSet);
            intersectionSet.IntersectWith(anotherSet);
            Console.WriteLine("Intersection of sets:");
            foreach (var item in intersectionSet)
            {
                Console.WriteLine(item);
            }
        }

    }
}
