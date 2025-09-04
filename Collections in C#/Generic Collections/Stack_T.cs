using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Generic_Collections
{
    internal class Stack_T
    {
        //Features:
        // 1. Generic Type Safety: Stack<T> is a generic collection, which means it can store elements of a specific type, providing type safety at compile time.
        // 2. LIFO (Last In, First Out) Principle: Stack<T> follows the LIFO principle, meaning the last element added to the stack is the first one to be removed.
        // 3. Dynamic Sizing: Stack<T> can dynamically resize itself as elements are added or removed, making it flexible for varying data sizes.
        // 4. Performance: Stack<T> provides O(1) time complexity for push and pop operations, making it efficient for stack operations.
        // 5. Built-in Methods: Stack<T> provides built-in methods like Push, Pop, Peek, and Contains for easy manipulation of stack elements.
        // 6. IEnumerable Interface: Stack<T> implements the IEnumerable interface, allowing for easy iteration over its elements using foreach loops.
        // 7. Thread Safety: Stack<T> is not thread-safe by default, but it can be made thread-safe using synchronization techniques if needed.
        //Disadvantages:
        // 1. Limited Functionality: Stack<T> is primarily designed for stack operations and may not be suitable for scenarios requiring more complex data structures or functionalities.
        // 2. Memory Overhead: Stack<T> may have some memory overhead due to its dynamic resizing and internal data structures, which can impact performance in memory-constrained environments.
        // 3. No Random Access: Stack<T> does not support random access to its elements, meaning you cannot directly access elements at specific positions like in an array or list.
        // 4. No Duplicate Elements: Stack<T> does not allow duplicate elements, which may be a limitation in certain use cases where duplicates are required.
        // 5. No Built-in Sorting: Stack<T> does not provide built-in sorting capabilities, so if you need to sort the elements in the stack, you would need to implement your own sorting logic.
        // 6. No Capacity Control: Stack<T> does not provide direct control over its capacity, meaning you cannot set a maximum size for the stack, which may lead to memory issues if the stack grows too large.
        //Use Cases:
        // 1. Expression Evaluation: Stack<T> is commonly used in expression evaluation algorithms, such as converting infix expressions to postfix or evaluating postfix expressions.
        // 2. Backtracking Algorithms: Stack<T> is often used in backtracking algorithms, such as solving mazes or generating permutations, where you need to keep track of previous states.
        // 3. Function Call Management: Stack<T> is used in managing function calls and maintaining the call stack in programming languages, allowing for nested function calls and recursion.
        // 4. Undo/Redo Functionality: Stack<T> can be used to implement undo/redo functionality in applications, where the most recent actions are stored in a stack and can be undone or redone as needed.
        // 5. Depth-First Search (DFS): Stack<T> is used in depth-first search algorithms for traversing graphs or trees, where nodes are explored by pushing them onto the stack and popping them off as they are visited.
        // 6. Parsing: Stack<T> is used in parsing algorithms, such as parsing mathematical expressions or programming languages, where the structure of the input needs to be analyzed and processed.
        // 7. Memory Management: Stack<T> can be used for managing memory in certain scenarios, such as implementing custom memory allocators or managing temporary data structures.
        //Ex:
        public Stack_T() {
            Stack<int> stack = new Stack<int>();
            // Push elements onto the stack
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);
            Console.WriteLine("Stack after pushing elements: " + string.Join(", ", stack));
            // Peek at the top element without removing it
            int topElement = stack.Peek();
            Console.WriteLine("Top element (Peek): " + topElement);
            // Pop elements from the stack
            int poppedElement = stack.Pop();
            Console.WriteLine("Popped element: " + poppedElement);
            Console.WriteLine("Stack after popping an element: " + string.Join(", ", stack));
            // Check if the stack contains a specific element
            bool containsTwo = stack.Contains(2);
            Console.WriteLine("Stack contains 2: " + containsTwo);
            // Get the number of elements in the stack
            int count = stack.Count;
            Console.WriteLine("Number of elements in the stack: " + count);

        }

      
    }
}
