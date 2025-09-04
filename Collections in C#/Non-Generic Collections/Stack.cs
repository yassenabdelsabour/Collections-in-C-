using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Collections_in_C_.Non_Generic_Collections
{
    internal class Stack
    {
        //Features: Last in, First Out.
        // Disadvantages: Non Generic.
        // Using: Undo / Redo, Persing.
        // (retracting the latest process of its currency
        // / re -implementing the process in which its language is Undo
        // / text analysis / code to understand its structure and ensure its validity).

        // Ex :
        public static void StackDemo()
        {
            // Creating a stack
            System.Collections.Stack stack = new System.Collections.Stack();

            // Adding elements to the stack

            stack.Push("One");
            stack.Push("Two");
            stack.Push("Three");
            stack.Push("Four");
            stack.Push("Five");
            Console.WriteLine("Stack elements:");

            // Displaying stack elements

            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }

            // Removing and displaying the top element

            Console.WriteLine($"\nPopped element: {stack.Pop()}");
            Console.WriteLine("\nStack elements after pop:");
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }

            // Peeking at the top element without removing it

            Console.WriteLine($"\nPeeked element: {stack.Peek()}");
            Console.WriteLine("\nStack elements after peek:");

            // Displaying stack elements again
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }
        }
    }
}
