using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Concurrent_Collections
{
    internal class BlockingCollection_T
    {
        //Features:
        //1.Thread-safe collection for producer-consumer scenarios.
        // 2.Supports bounding and blocking operations.
        //3. Implements IProducerConsumerCollection<T> interface.
        //4. Can be used with multiple producers and consumers.
        //5. Provides methods for adding and taking items with optional timeouts.
        //6. Supports cancellation through CancellationToken.
        //7. Can be used with LINQ queries.
        //Disadvantages:
        //1. Overhead of synchronization may impact performance in high-throughput scenarios.
        //2. Limited to in-memory storage, not suitable for large datasets.
        //3. Not suitable for scenarios requiring ordered processing of items.
        //4. Requires careful handling of completion and disposal to avoid resource leaks.
        //5. May lead to deadlocks if not used correctly in complex scenarios.
        //Use Case:
        //1. Producer-consumer scenarios where multiple threads produce and consume items concurrently.
        //2. Scenarios requiring bounded capacity to limit resource usage.
        //3. Situations where blocking behavior is desired when the collection is full or empty.
        //4. Real-time data processing applications where items need to be processed as they arrive.
        //5. Scenarios requiring cancellation support for long-running operations.
        // 6. Suitable for scenarios where thread safety is a primary concern.
        //7. Can be used in scenarios where items need to be processed in parallel by multiple consumers.
        //8. Ideal for scenarios where the order of item processing is not critical.
        //9. Useful in scenarios where items need to be processed with timeouts or cancellation support.
        //10. Can be used in scenarios where items need to be processed using LINQ queries for filtering or transformation.
        //11. Suitable for scenarios where items need to be processed in a non-blocking manner using TryAdd and TryTake methods.
        //12. Can be used in scenarios where items need to be processed with a bounded capacity to limit resource usage.
        // Ex:
        public BlockingCollection_T() {
            var blockingCollection = new System.Collections.Concurrent.BlockingCollection<int>(boundedCapacity: 5);
            // Producer Task
            Task producer = Task.Run(() =>
            {
                for (int i = 0; i < 10; i++)
                {
                    blockingCollection.Add(i);
                    Console.WriteLine($"Produced: {i}");
                    Task.Delay(100).Wait(); // Simulate work
                }
                blockingCollection.CompleteAdding();
            });
            // Consumer Task
            Task consumer = Task.Run(() =>
            {
                foreach (var item in blockingCollection.GetConsumingEnumerable())
                {
                    Console.WriteLine($"Consumed: {item}");
                    Task.Delay(150).Wait(); // Simulate work
                }
            });
            Task.WaitAll(producer, consumer);
        }
    }
}
