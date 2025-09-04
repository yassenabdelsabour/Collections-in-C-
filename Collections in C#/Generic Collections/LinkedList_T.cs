using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Generic_Collections
{
    internal class LinkedList_T
    {
        //Features:
        //1. Doubly Linked List: Each node contains references to both the next and previous nodes, allowing for efficient traversal in both directions.
        // 2. Dynamic Size: The size of a LinkedList<T> can grow and shrink dynamically as elements are added or removed.
        // 3. Efficient Insertions/Deletions: Adding or removing nodes is efficient, especially when the position is known, as it involves updating a few references.
        // 4. Generic: LinkedList<T> is a generic collection, allowing you to create linked lists of any data type.
        //5. Implements ICollection<T>, IEnumerable<T>, and other interfaces, providing standard collection functionalities.
        // Disadvantages:
        // 1. Memory Overhead: Each node in a LinkedList<T> requires additional memory for storing references to the next and previous nodes, leading to higher memory usage compared to arrays or lists.
        // 2. Sequential Access: Accessing elements by index is inefficient (O(n) time complexity) since it requires traversing the list from the beginning or end.
        //3. Cache Performance: Linked lists may have poorer cache performance compared to arrays due to non-contiguous memory allocation.
        // 4. Complexity: The implementation and management of linked lists can be more complex than simpler data structures like arrays or lists.
        // Use Cases:
        // 1. Frequent Insertions/Deletions: LinkedList<T> is ideal for scenarios where frequent insertions and deletions occur, especially in the middle of the collection.
        // 2. Implementing Stacks and Queues: LinkedList<T> can be used to implement stack and queue data structures efficiently.
        // 3. Maintaining Order: When the order of elements is important and needs to be preserved during insertions and deletions.
        // 4. When you need to traverse the collection in both directions (forward and backward).
        // 5. When the size of the collection is unknown or changes frequently, making dynamic resizing advantageous.
        // Ex:
        public LinkedList_T() {
            LinkedList<int> linkedList = new LinkedList<int>();
            // Adding elements
            linkedList.AddLast(1);
            linkedList.AddLast(2);
            linkedList.AddLast(3);
            linkedList.AddFirst(0);
            Console.WriteLine("LinkedList after adding elements:");
            foreach (var item in linkedList)
            {
                Console.WriteLine(item);
            }
            // Removing elements
            linkedList.Remove(2);
            Console.WriteLine("LinkedList after removing element '2':");
            foreach (var item in linkedList)
            {
                Console.WriteLine(item);
            }
            // Traversing the list
            Console.WriteLine("Traversing the LinkedList:");
            var currentNode = linkedList.First;
            while (currentNode != null)
            {
                Console.WriteLine(currentNode.Value);
                currentNode = currentNode.Next;
            }

        }
    }
}
