using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Concurrent_Collections
{
    internal class ConcurrentBag_T
    {
        // Features:
        // 1. Thread-Safe: ConcurrentBag<T> is designed for concurrent access, allowing multiple threads to add and remove items safely without additional synchronization.
        // 2. Unordered Collection: It does not maintain any specific order of elements, making it suitable for scenarios where order is not important.
        // 3. Fast Add and Remove: It provides fast operations for adding and removing items, making it efficient for scenarios with frequent modifications.
        // 4. Lock-Free: ConcurrentBag<T> uses lock-free algorithms to minimize contention and improve performance in multi-threaded environments.
        // 5. Supports Duplicates: It allows duplicate items, meaning the same item can be added multiple times.
        // 6. Thread-Local Storage: Each thread has its own local storage for items, which can improve performance by reducing contention between threads.
        // 7. Enumeration: It provides a way to enumerate the items in the bag, but the order of enumeration is not guaranteed to be consistent.
        // 8. Part of System.Collections.Concurrent: It is part of the System.Collections.Concurrent namespace, which contains other thread-safe collections like ConcurrentDictionary and ConcurrentQueue.
        // 9. Suitable for Producer-Consumer Scenarios: It is often used in producer-consumer scenarios where multiple threads produce items and multiple threads consume them.
        // 10. Memory Efficiency: It is designed to be memory efficient, minimizing overhead when storing items.
        // Disadvantages:
        // 1. No Order Guarantee: Since ConcurrentBag<T> does not maintain any specific order of elements, it may not be suitable for scenarios where the order of items is important.
        // 2. Potential for High Memory Usage: In scenarios with a large number of threads, each thread may maintain its own local storage, which can lead to increased memory usage.
        // 3. Limited Functionality: Compared to other collections, ConcurrentBag<T> has limited functionality and does not support features like sorting or searching.
        // 4. Complexity: The internal implementation of ConcurrentBag<T> can be complex, which may lead to unexpected behavior in certain scenarios.
        // 5. Not Suitable for All Scenarios: It may not be the best choice for all concurrent scenarios, and other collections like ConcurrentQueue or ConcurrentDictionary may be more appropriate depending on the use case.
        // 6. Enumeration Overhead: Enumerating the items in a ConcurrentBag<T> can be less efficient than other collections, especially if the bag is large or heavily modified during enumeration.
        //  Use Cases:
        // 1. Producer-Consumer Scenarios: ConcurrentBag<T> is well-suited for scenarios where multiple threads produce items and multiple threads consume them, such as in task scheduling or work distribution.
        // 2. Caching: It can be used as a cache for storing frequently accessed items in a multi-threaded environment, allowing threads to quickly add and retrieve items without contention.
        // 3. Temporary Storage: ConcurrentBag<T> can serve as a temporary storage for items that need to be processed by multiple threads, such as in parallel processing or data aggregation.
        // 4. Load Balancing: It can be used to distribute work among multiple threads, allowing threads to pick up tasks from the bag as they become available.
        // 5. Resource Pooling: ConcurrentBag<T> can be used to manage a pool of reusable resources, such as database connections or network sockets, allowing threads to borrow and return resources as needed.
        // 6. Parallel Algorithms: It can be used in parallel algorithms where multiple threads need to share and process a collection of items concurrently.
        // 7. Event Handling: ConcurrentBag<T> can be used to store event handlers or callbacks in a multi-threaded application, allowing threads to add and invoke handlers safely.
        // 8. Real-Time Data Processing: It can be used in real-time data processing scenarios where multiple threads need to process incoming data concurrently, such as in streaming applications or sensor data processing.
        // Ex:
        public ConcurrentBag_T() {
            var bag = new System.Collections.Concurrent.ConcurrentBag<int>();
            // Adding items to the ConcurrentBag
            bag.Add(1);
            bag.Add(2);
            bag.Add(3);
            // Removing an item from the ConcurrentBag
            if (bag.TryTake(out int item))
            {
                Console.WriteLine($"Removed item: {item}");
            }
            // Checking the count of items in the ConcurrentBag
            Console.WriteLine($"Count: {bag.Count}");
            // Enumerating through the items in the ConcurrentBag
            foreach (var i in bag)
            {
                Console.WriteLine(i);
            }
        }
    }
}
