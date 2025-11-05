using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Generics__Collections
{
    public class Storage<T>
    {
        private T _data;

        public void SetData(T data)
        {
            _data = data;
        }
        public T GetData()
        {
            return _data;
        }

        public void Print<T>(T data)
        {
            Console.WriteLine(data);
        }
    }
}