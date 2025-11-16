using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamPrepration
{
    class Program
    {
        static void Main(string[] args)
        {
            First f1 = new First();
            firstClass fc1 = new firstClass();
            f1.Print();
            fc1.PrintSecond();
            First.PrintStatic();

            Console.ReadKey();
        }
    }
    class First
    {
        public void Print()
        {
            Console.WriteLine("This is my name");
        }
        public static void PrintStatic()
        {
            Console.WriteLine("Hii");
        }
    }
}
