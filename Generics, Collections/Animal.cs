using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Generics__Collections
{
    public class Animal<T> where T : struct
    {
        public T Name { get; set; }

        public T GetName()
        {
            return Name;
        }
    }
}