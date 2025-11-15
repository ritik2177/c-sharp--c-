using System;
using System.Threading;

namespace csTutorial
{
    class SingleThread
    {
        public static void Test1()
        {
            for (int i = 1; i <= 30; i++)
            {
                Console.WriteLine("Test1 " + i);
            }
        }
        public static void Test2()
        {
            for (int i = 1; i <= 30; i++)
            {
                Console.WriteLine("Test2 " + i);
            }
        }
        public static void Test3()
        {
            for (int i = 1; i <= 30; i++)
            {
                if (i == 15)
                {
                    Console.WriteLine("Test2 is going to sleep");
                    Thread.Sleep(10000);
                    Console.WriteLine("Test2 woke up");
                }
                Console.WriteLine("Test3 " + i);
            }
        }
        static void Main(string[] args)
        {
            Test1();
            Test2();
            Test3();
            Console.ReadKey();
        }
    }
}
