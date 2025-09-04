using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Generic_Collections
{
    internal class Queue_T
    {
        // Features of Queue<T>:
        // 1. Generic: Queue<T> is a generic collection, meaning it can store elements of any specified type.
        // 2. FIFO (First In, First Out): Elements are added to the end of the queue and removed from the front.
        // 3. Dynamic Sizing: The queue can grow and shrink as needed.
        // 4. Thread-Safe Operations: Queue<T> provides methods that are safe for use in multi-threaded scenarios.
        // 5. Enumeration: You can iterate through the elements in the queue using foreach.
        // 6. Peek Method: Allows you to view the element at the front of the queue without removing it.
        // 7. Clear Method: You can remove all elements from the queue at once.
        // 8. Count Property: Provides the number of elements currently in the queue.
        // 9. Contains Method: Allows you to check if a specific element exists in the queue.
        // 10. ToArray Method: Converts the queue to an array.
        // 11. CopyTo Method: Copies the elements of the queue to an existing array, starting at a specified array index.
        // 12. Enqueue and Dequeue Methods: Used to add and remove elements from the queue.
        // 13. Supports LINQ: You can use LINQ queries to filter, project, and aggregate data in the queue.
        // Disadvantages of Queue<T>:
        // 1. Limited Access: You can only access the front and back of the queue, making it less flexible than other collections like List<T>.
        // 2. Performance Overhead: While Queue<T> is efficient for enqueue and dequeue operations, it may have performance overhead compared to arrays for certain operations.
        // 3. No Random Access: You cannot access elements by index, which can be a limitation in some scenarios.
        // 4. Memory Overhead: Like other dynamic collections, Queue<T> may have memory overhead due to resizing and internal data structures.
        // Use Cases of Queue<T>:
        // 1. Task Scheduling: Managing tasks in a first-come, first-served manner.
        // 2. Print Spooling: Managing print jobs in the order they are received.
        // 3. Breadth-First Search: Implementing algorithms that require exploring nodes level by level.
        // 4. Real-Time Data Processing: Handling streams of data where order matters.
        // 5. Event Handling: Managing events in the order they occur.
        // 6. Resource Management: Managing a pool of resources that need to be allocated and deallocated in order.
        // 7. Simulation: Modeling scenarios where entities arrive and are processed in a specific order.
        // 8. Messaging Systems: Implementing message queues for inter-process communication.
        // 9. Undo/Redo Functionality: Managing a history of actions in applications.
        // 10. Buffering: Temporarily storing data before processing it in the order it was received.
        // Example of using Queue<T>:
        public Queue_T(List<int> list) {

            Queue<int> queue = new Queue<int>();
            // Enqueue elements
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            Console.WriteLine("Queue after Enqueue operations:");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            // Peek at the front element
            Console.WriteLine("Front element (Peek): " + queue.Peek());
            // Dequeue elements
            Console.WriteLine("Dequeue element: " + queue.Dequeue());
            Console.WriteLine("Dequeue element: " + queue.Dequeue());
            Console.WriteLine("Queue after Dequeue operations:");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            // Check the count
            Console.WriteLine("Current count: " + queue.Count);
            // Clear the queue
            queue.Clear();
            Console.WriteLine("Queue cleared. Current count: " + queue.Count);
        }
    }
}
