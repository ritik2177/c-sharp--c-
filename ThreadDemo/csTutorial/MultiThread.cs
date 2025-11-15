using System;
using System.Threading;

namespace csTutorial
{
    class MultiThread
    {
        public static void Test1()
        {
            Console.WriteLine("T1 Thread Started");
            for (int i = 1; i <= 30; i++)
            {
                Console.WriteLine("Test1 " + i);
            }
            Console.WriteLine("T1 Thread Ended");
        }
        public static void Test2()
        {
            Console.WriteLine("T2 Thread Started");
            for (int i = 1; i <= 30; i++)
            {
                Console.WriteLine("Test2 " + i);
            }
            Console.WriteLine("T2 Thread Ended");
        }
        public static void Test3()
        {
            Console.WriteLine("T3 Thread Started");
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
            Console.WriteLine("T3 Thread Ended");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Main Thread Started");
            Thread t1 = new Thread(Test1);
            Thread t2 = new Thread(Test2);
            Thread t3 = new Thread(Test3);

            t1.Start();
            t2.Start();
            t3.Start();

           
            Console.WriteLine("Main Thread Ended");
            Console.ReadKey();
        }
    }
}
