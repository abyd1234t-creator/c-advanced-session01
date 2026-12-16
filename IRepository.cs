using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1_advanced_C_
{
    public interface IRepository<T>
    {
        void Add(T items);
        T Get(int id);
    }
}
