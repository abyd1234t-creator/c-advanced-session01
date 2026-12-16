using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1_advanced_C_
{
    internal class Counter<T>//Q18
    {
        public static int count;
        static Counter()
        {
            Console.WriteLine();
        }
        public Counter()
        {
            count++;
        }
        public static void Print()
        {
            Console.WriteLine($"Counter {typeof(T).Name}.Count = {count}");
        }
    }

}
