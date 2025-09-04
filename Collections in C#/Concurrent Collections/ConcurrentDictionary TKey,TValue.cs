using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Concurrent_Collections
{
    internal class ConcurrentDictionary_TKey_TValue
    {
        // Features:
        //1. Thread-Safe: ConcurrentDictionary is designed for concurrent access, allowing multiple threads to read and write without additional synchronization.
        //2. High Performance: It provides better performance in multi-threaded scenarios compared to Dictionary<TKey, TValue> with external locking.
        //3. Atomic Operations: Supports atomic operations like AddOrUpdate and GetOrAdd, which are useful for concurrent scenarios.
        //4. Lock-Free Reads: Read operations are lock-free, which improves performance for read-heavy workloads.
        //5. Supports Key-Value Pairs: Like Dictionary<TKey, TValue>, it stores data in key-value pairs.
        // Disadvantages:
        //1. Overhead: ConcurrentDictionary has more overhead than a regular Dictionary due to its thread-safety mechanisms, which can lead to slower performance in single-threaded scenarios.
        //2. Complexity: The internal implementation is more complex, which can make it harder to understand and debug.
        // 3. Limited Features: Some features available in Dictionary<TKey, TValue> (like custom comparers) may not be fully supported or behave differently.
        // Use Cases:
        //1. Multi-Threaded Applications: Ideal for applications where multiple threads need to read and write to a shared collection.
        //2. Caching: Useful for caching scenarios where data is frequently read and updated by different threads.
        //3. Real-Time Data Processing: Suitable for scenarios involving real-time data processing where concurrent access to shared data is required.
        //4. Producer-Consumer Scenarios: Effective in scenarios where multiple producers and consumers interact with a shared collection.
        //5. High-Concurrency Environments: Best suited for environments with high levels of concurrency where traditional locking mechanisms would lead to contention and performance bottlenecks.
        // Ex:
        public ConcurrentDictionary_TKey_TValue()
        {
            
            var concurrentDictionary = new System.Collections.Concurrent.ConcurrentDictionary<string, string>();
            // Adding key-value pairs
            concurrentDictionary.TryAdd("1", "One");
            concurrentDictionary.TryAdd("2", "Two");
            // Updating a value
            concurrentDictionary.AddOrUpdate("1", "One", (key, oldValue) => "Updated One");
            // Retrieving a value
            if (concurrentDictionary.TryGetValue("1", out string value))
            {
                Console.WriteLine($"Key: 1, Value: {value}");
            }
            // Removing a key-value pair
            concurrentDictionary.TryRemove("2", out _);
            // Displaying all key-value pairs
            foreach (var kvp in concurrentDictionary)
            {
                Console.WriteLine($"Key: {kvp.Key}, Value: {kvp.Value}");
            }
        }

    }
}
