using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Concurrent_Collections
{
    internal class ConcurrentStack_T
    {
        //Features:
        //1. Thread-Safe: ConcurrentStack<T> is designed for concurrent access, allowing multiple threads to push and pop items safely without additional synchronization.
        //2. Lock-Free: It uses lock-free algorithms to minimize contention and improve performance in multi-threaded scenarios.
        //3. LIFO Order: It follows the Last-In-First-Out (LIFO) principle, meaning the most recently added item is the first to be removed.
        //4. Generic: Being a generic collection, it can store any data type, providing type safety and flexibility.
        //5. High Performance: It is optimized for high-throughput scenarios, making it suitable for applications that require fast and frequent access to the stack.
        //6. Atomic Operations: Operations like Push and Pop are atomic, ensuring that they complete without interruption, which is crucial in multi-threaded environments.
        //7. Enumeration: It supports enumeration, allowing you to iterate through the items in the stack, although the order of items during enumeration is not guaranteed to be consistent with the LIFO order due to concurrent modifications.
        //8. Capacity Management: It dynamically manages its capacity, growing as needed to accommodate more items.
        //9. Integration with Task Parallel Library (TPL): It works well with TPL, making it easier to implement parallel processing patterns.
        //10. Part of System.Collections.Concurrent Namespace: It is part of the System.Collections.Concurrent namespace, which contains other thread-safe collections like ConcurrentQueue<T> and ConcurrentDictionary<TKey, TValue>.
        //11. Exception Handling: It provides mechanisms to handle exceptions that may occur during concurrent operations, ensuring robustness in multi-threaded applications.
        //12. Compatibility: It is compatible with .NET Framework 4.0 and later versions, as well as .NET Core and .NET 5/6/7, making it widely usable across different .NET applications.
        //13. Memory Efficiency: It is designed to be memory efficient, minimizing overhead while providing thread-safe operations.
        //14. Support for Cancellation: It can be used in conjunction with cancellation tokens to support cooperative cancellation in multi-threaded scenarios.
        //15. Interoperability: It can interoperate with other collections and data structures, allowing for flexible data management in complex applications.
        //16. Custom Comparers: It allows the use of custom comparers for specific data types, enhancing its versatility in handling different types of data.
        //Disadvantages:
        //1. Complexity: The internal implementation of ConcurrentStack<T> is more complex than a regular stack, which can make it harder to understand and debug.
        //2. Overhead: The lock-free algorithms used in ConcurrentStack<T> can introduce some overhead compared to a simple stack, especially in low-contention scenarios.
        //3. Non-Deterministic Order: Due to concurrent modifications, the order of items during enumeration may not be consistent with the LIFO order, which can be confusing in some scenarios.
        //4. Limited Use Cases: ConcurrentStack<T> is specifically designed for scenarios where multiple threads need to access a stack concurrently, which may not be necessary for all applications.
        //5. Learning Curve: Developers unfamiliar with concurrent programming may find it challenging to use ConcurrentStack<T> effectively.
        //6. Potential for Starvation: In high-contention scenarios, some threads may experience starvation, where they are unable to access the stack due to other threads continuously accessing it.
        //Use Cases:
        //1. Multi-Threaded Applications: ConcurrentStack<T> is ideal for applications that require multiple threads to push and pop items concurrently, such as web servers or background processing systems.
        //2. Task Scheduling: It can be used in task scheduling systems where tasks need to be managed in a LIFO order, allowing for efficient task execution and management.
        //3. Work Stealing: In parallel processing scenarios, ConcurrentStack<T> can be used for work-stealing algorithms, where idle threads can "steal" work from other threads' stacks.
        //Ex:
        public ConcurrentStack_T() {

            var concurrentStack = new System.Collections.Concurrent.ConcurrentStack<int>();
            // Pushing items onto the stack
            concurrentStack.Push(1);
            concurrentStack.Push(2);
            concurrentStack.Push(3);
            Console.WriteLine("Items pushed onto the ConcurrentStack.");
            // Popping an item from the stack
            if (concurrentStack.TryPop(out int result))
            {
                Console.WriteLine($"Popped item: {result}");
            }
            else
            {
                Console.WriteLine("Failed to pop an item.");
            }
            // Peeking at the top item without removing it
            if (concurrentStack.TryPeek(out int peekResult))
            {
                Console.WriteLine($"Top item (peek): {peekResult}");
            }
            else
            {
                Console.WriteLine("Failed to peek at the top item.");
            }
            // Enumerating through the stack
            Console.WriteLine("Current items in the ConcurrentStack:");
            foreach (var item in concurrentStack)
            {
                Console.WriteLine(item);
            }
        }
    }
}
