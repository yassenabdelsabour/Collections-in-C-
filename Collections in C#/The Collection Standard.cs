using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_
{
    internal class The_Collection_Standard
    {
        //1) Based on the order (Order)

        //You need to keep the order that the elements were added?
        //➝ Use the<t> or queue <y>.

        //You need the opposite (LIFO)?
        //➝ Use Stack <y>.

        //Isn't the arrangement difference?
        //➝ Use hashset <y> or Concurrentbag <y>.

        //2) Based on access(Access)

        //You need to reach the INDEXING?
        //➝ list<y> or array.

        //You need access to a key?
        //➝ Dictionary<TKEY, Tvalue> or Sorteddcessary<TKEY, TVALue>.

        //You need to arrange according to the key?
        //➝ Sortedlist<TKEY, TVALUE> or Sorteddationary<Tkey, Tvalue>.

        // 3) Based on repetition(Duplicates)

        //If you need to prevent repetition:
        //➝ HashSet<y>(non -arranged).
        //➝ SortedSet<y>(salary).

        //If repetition is allowed:
        //➝ List<t>, queue<t>, stak<t>.

        //4) Based on performance and data size

        //You need to add/fast deletion in the middle?
        //➝ Linkedlist<y>(but the random access is weak).

        //You need a very fast search by key?
        //➝ dictionary<tKey, tvalue>(O (1) approximately.

        //Do you need sports operations(Union, Interest, Except)?
        //➝ Hashset<y> or SortedSet<y>.

        //You always need a natural arrangement?
        //➝ SortedSet<y> or sorteddicationary<tKey, tvalue>.

        // 5) Depending on the synchronization(Thread-SAFETY)

        //If you have one single-ahreaded ➝ any regular color.

        //If you have multi-ahreaded:

        //Concurrentqueue<T> ➝ FIFO.

        //Concurrentstack<y> ➝ ➝ lifo.

        //Concurrentbag<y> ➝ UnordERED, suitable if the arrangement is not important.

        //Concurrentdicationary<tKey, tvalue> ➝ for operations on keys/values.

        // 6) Based on the size of the data

        //Fixed and small ➝ Use Array.

        //Dynamic and very change ➝ Use the <t> or Linkedlist <t>.

        //Very huge and need high elasticity ➝ often dtualary or hashset.
    }
}
