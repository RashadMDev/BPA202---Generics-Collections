using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Generics__Collections
{
    public class Student<T1, T2>
    {
        public T1 MyProperty1 { get; set; }
        public T2 MyProperty2 { get; set; }

        public Student(T1 prop1, T2 prop2)
        {
            MyProperty1 = prop1;
            MyProperty2 = prop2;
        }


    }
}