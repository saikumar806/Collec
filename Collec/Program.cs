using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collec
{
    /*
     * Collections :
     * Collections are used to store, manage and manipulate groups of related objects.
     * Collections provide a way to work with multiple items as a single unit.
     * Collections are data structures that hold a group of objects. Unlike arrays, collections can grow and shrink dynamically.
     * Collections are part of the System.Collections namespace and provide various types of collections such as lists, dictionaries, queues, and stacks.
     * Non Generic Collections:
     * ArrayList: A dynamic array that can grow and shrink in size. It can store any type of object.
     * Hashtable: A collection of key-value pairs that provides fast lookups based on keys. It is not type-safe.
     * Stack: A last-in-first-out (LIFO) collection that allows adding and removing items from the top.
     * Queue: A first-in-first-out (FIFO) collection that allows adding items to the end and removing items from the front.
     * 
     * Generic Collections:
     * ystem.Collections.Generic namespace provides type-safe collections that can store objects of a specific type.
     * List<T>: A dynamic array that can grow and shrink in size.
     * It is type-safe and can store objects of a specific type.
     * Dictionary<TKey, TValue>: A collection of key-value pairs that provides fast lookups based on keys.
     * Queue<T>: A first-in-first-out (FIFO) collection that allows adding items to the end and removing items from the front.
     * Stack<T>: A last-in-first-out (LIFO) collection that allows adding and removing items from the top.
     * 
     * Stack<T>:
     * Stack<T> is a generic collection that represents a last-in-first-out (LIFO) collection of objects.
     * If we add an item to a Stack<T>, it is placed on the top of the stack.
     * IF we remove an item from a Stack<T>, the item that was added last is removed first.
     * Push() method is used to add an item to the top of the stack.
     * Pop() method is used to remove and return the item from the top of the stack.
     * 
     */


    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> mystack = new Stack<int>();
            // Adding items to the stack
            mystack.Push(10);
            mystack.Push(20);
            mystack.Push(30);
            mystack.Push(40);
            mystack.Push(50);
            mystack.Push(60);
            // Displaying the number of items in the stack
            Console.WriteLine("Items in the stack:");
            foreach (var item in mystack)
            {
                Console.WriteLine(item);
            }
            // Removing items from the stack
            Console.WriteLine("\nRemoving items from the stack:");
            Console.WriteLine("Popped item: " + mystack.Pop());// Removes the top item (60)
            Console.WriteLine("stack after popping an item:");
            foreach (var item in mystack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("peeked item: " + mystack.Peek()); // Returns the top item (50) without removing it

        }
    }
}
