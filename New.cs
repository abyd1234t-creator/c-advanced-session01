using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1_advanced_C_
{
    internal class New<T> where T :new()
    {
        public New() { }
    }
}
