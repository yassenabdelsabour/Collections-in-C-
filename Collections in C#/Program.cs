namespace Collections_in_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("A comparison between the Collections in C# in terms of features, disadvantages and use");
            #region Non-Generic Collections

            #region 01 ArrayList
            Non_Generic_Collections.ArrayList.ArrayListDemo();
            #endregion

            Console.WriteLine("==========================");

            #region 02 Hashtable
            Non_Generic_Collections.Hashtable hashtable = new Non_Generic_Collections.Hashtable("1", "One");
            Non_Generic_Collections.Hashtable hashtable2 = new Non_Generic_Collections.Hashtable();

            #endregion

            Console.WriteLine("==========================");

            #region 03 Stack
            Non_Generic_Collections.Stack.StackDemo();
            #endregion

            Console.WriteLine("==========================");

            #region 04 Queue
            Non_Generic_Collections.Queue queue = new Non_Generic_Collections.Queue(new List<int> { 1, 2, 3, 4, 5 });
            #endregion

            Console.WriteLine("==========================");
            #endregion

            Console.WriteLine("==========================");

            #region Generic Collections

            #region 01 List_T
            Generic_Collections.List_T list = new Generic_Collections.List_T();
            
            #endregion

            Console.WriteLine("==========================");

            #region 02 Dictionary TKey, TValue
            Generic_Collections.Dictionary_TKey_TValue dictionary = new Generic_Collections.Dictionary_TKey_TValue(new List<KeyValuePair<string, string>> {
                
                new KeyValuePair<string, string>("1", "One"),
                new KeyValuePair<string, string>("2", "Two"),
                new KeyValuePair<string, string>("3", "Three"),
                new KeyValuePair<string, string>("4", "Four"),
                new KeyValuePair<string, string>("5", "Five"),
            });
            dictionary.Add("6", "Six");
            Console.WriteLine("Dictionary Contains Key '3': " + dictionary.ContainsKey("3"));
            Console.WriteLine("Dictionary Contains Value 'Three': " + dictionary.ContainsValue("Three"));
            
            dictionary.Remove("3");
             
            Console.WriteLine("Dictionary Contains Key '3' after Remove: " + dictionary.ContainsKey("3"));
            dictionary.Clear();
            Console.WriteLine("Dictionary Count after Clear: " + dictionary.Count);








            #endregion

            Console.WriteLine("==========================");

            #region 03 SortedDictionary TKey, TValue

            Generic_Collections.SortedDictionary_TKey_TValue sortedDictionary = new Generic_Collections.SortedDictionary_TKey_TValue();

            #endregion

            Console.WriteLine("==========================");

            #region 04 SortedList TKey, TValue
            Generic_Collections.SortedList_TKey_TValue sortedList = new Generic_Collections.SortedList_TKey_TValue();

            #endregion

            Console.WriteLine("==========================");

            #region 05 HashSet_T
            Generic_Collections.HashSet_T hashSet = new Generic_Collections.HashSet_T();

            #endregion


            Console.WriteLine("==========================");

            #region 06 SortedSet_T
            Generic_Collections.SortedSet_T sortedSet = new Generic_Collections.SortedSet_T();

            #endregion


            Console.WriteLine("==========================");

            #region 07 LinkedList_T
            Generic_Collections.LinkedList_T linkedList = new Generic_Collections.LinkedList_T();

            #endregion


            Console.WriteLine("==========================");


            #region 08 Queue_T
            Generic_Collections.Queue_T queue_T = new Generic_Collections.Queue_T([1, 2, 3, 4, 5]);

            #endregion

            Console.WriteLine("==========================");

            #region 09 Stack_T
            Generic_Collections.Stack_T stack_T = new();
            #endregion

            #endregion

            Console.WriteLine("==========================");

            #region Concurrent Collections
            #region 01 ConcurrentDictionary TKey, TValue
            Concurrent_Collections.ConcurrentDictionary_TKey_TValue concurrentDictionary = new Concurrent_Collections.ConcurrentDictionary_TKey_TValue();

            #endregion

            Console.WriteLine("==========================");

            #region 02 ConcurrentQueue_T
            Concurrent_Collections.ConcurrentQueue_T concurrentQueue = new Concurrent_Collections.ConcurrentQueue_T();
            #endregion

            Console.WriteLine("==========================");

            #region 03 ConcurrentStack_T
            Concurrent_Collections.ConcurrentStack_T concurrentStack = new Concurrent_Collections.ConcurrentStack_T();

            #endregion

            Console.WriteLine("==========================");

            #region 04 BlockingCollection_T
            Concurrent_Collections.BlockingCollection_T blockingCollection = new Concurrent_Collections.BlockingCollection_T();
            #endregion

            Console.WriteLine("==========================");


            #region 05 ConcurrentBag_T
            Concurrent_Collections.ConcurrentBag_T concurrentBag = new Concurrent_Collections.ConcurrentBag_T();
            #endregion


            Console.WriteLine("==========================");


            #endregion

            

            #region Specialized Collections

            #region 01 NameValueCollection
            Specialized_Collections.NameValueCollection nameValueCollection = new Specialized_Collections.NameValueCollection();
            #endregion

            Console.WriteLine("==========================");

            #region 02 OrderedDictionary
            Specialized_Collections.OrderedDictionary.OrderedDictionaryDemo();

            #endregion

            Console.WriteLine("==========================");

            #region 03 StringCollection
            Specialized_Collections.StringCollection stringCollection = new Specialized_Collections.StringCollection();
            #endregion

            #endregion


        }
    }
}
