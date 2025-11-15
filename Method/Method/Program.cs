using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Method
{
    class MethodOverloading
    {
        public void Add(int x, int y)
        {
            Console.WriteLine("addition of two integers :" +(x+y));
        }
        public void Add(int x, int y, int z)
        {
            Console.WriteLine("addition of Integers integers :" + (x + y+z));
        }
        public void Add(double x, double y)
        {
            Console.WriteLine("addition of two doubles :" + (x + y));
        }


        static void Main(string[] args)
        {
            MethodOverloading ov = new MethodOverloading();
            ov.Add(5,6);
            ov.Add(5,2,1);
            ov.Add(4.2, 1.2);
            Console.ReadKey();
        }
    }
}
