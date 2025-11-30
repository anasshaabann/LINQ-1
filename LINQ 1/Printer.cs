using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_1
{
    public static class Printer<T>
    {
        public static void Print(IEnumerable<T> collection)
        {
            foreach (var item in collection)
            {
                Console.WriteLine(item);// 
            }
        }
    }
}
