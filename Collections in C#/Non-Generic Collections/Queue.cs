using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Collections_in_C_.Non_Generic_Collections
{
    internal class Queue
    {
        //1.  First in First Out

        //2. Quick operations
        //Enmentue() : Add an element 

        //Dequeue() : Remove an element 

        //Peek() : Preview of the element 

        //3. Dynamic size
        //It expands automatically when needed

        //Disadvantages
        //1. Limited arrival
        //You can only reach the first element in the queue

        //There is no random access to other elements

        //2. Do not support direct amendment
        //You cannot modify an element in the middle of the queue

        //You cannot remove the ingredient not directly

        //3. Low research efficiency
        //Search for a specific element o(n)

        //Use Cases

        // Ex :
       
        public Queue(IEnumerable<int> items)
        {
            Queue<int> queue = new(items);
            Console.WriteLine("Initial Queue: ");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Enqueue 6 to the Queue");
            queue.Enqueue(6);
            Console.WriteLine("Queue after Enqueue: ");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Dequeue an element from the Queue: " + queue.Dequeue());
            Console.WriteLine("Queue after Dequeue: ");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Peek an element from the Queue: " + queue.Peek());
            Console.WriteLine("Queue after Peek: ");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }


        }
    }
}
