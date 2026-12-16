using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1_advanced_C_
{
    public class Container<T>
    {
        private List<T> items { get; set; } = new List<T>();    
        public void Add (T item)
        {
            items.Add(item);
        }
        public T Get(int  index)
        {
            if (index < 0 || index >= items.Count) return default!;
            return items[index];
        }
    }
}
