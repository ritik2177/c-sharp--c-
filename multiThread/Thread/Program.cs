using System;
using System.Threading;
using System.Diagnostics;


namespace SomeThing
{
        class Test
        {
            static long counter1, counter2;
            public static void Performance1()
            {
                for(int i=1; i<=1000000000; i++)
                {
                    counter1++;
                }
            }

            public static void Performance2()
            {
                for (int i = 1; i <= 1000000000; i++)
                {
                    counter2++;
                }
            }
         static void Main(string[] args)
        {
            Thread t1 = new Thread(Performance1);
            Thread t2 = new Thread(Performance2);

            Stopwatch sw = new Stopwatch();
            sw.Start();

            //Performance1();
            //Performance2();     //calling the method using single Thread

            t1.Start();
            t2.Start();          //calling method using multiple Thread

            sw.Stop();

            Console.WriteLine("Time taken by methods : " + sw.ElapsedMilliseconds);
            Console.ReadKey();
        }
           
        }
}
