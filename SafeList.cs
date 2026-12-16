using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1_advanced_C_
{
    internal class SafeList<T>// Q14
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }
        public T Get(int index)
        {
            if (index < 0 || index >= items.Count)
                return default(T)!;

            return items[index];
        }
    }
}
