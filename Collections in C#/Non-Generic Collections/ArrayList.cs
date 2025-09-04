using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Collections_in_C_.Non_Generic_Collections
{
    internal class ArrayList
    {
        //Features: dynamic size - fast access in Index.

        //Disadvantages: Type-SAFE(Boxing/Unboxing).

        //Use: before generics(now replaced by List <y>).

        // Ex :
        public static void ArrayListDemo()
        {
            System.Collections.ArrayList arrayList = new System.Collections.ArrayList();
            arrayList.Add(1);
            arrayList.Add("Hello");
            arrayList.Add(2.5);
            arrayList.Add(true);
            foreach (var item in arrayList)
            {
                Console.WriteLine(item);
            }
        }


    }
}
