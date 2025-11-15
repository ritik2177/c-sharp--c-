using System;
using System.Threading;

namespace csTutorial
{
    class Program  // here we set the name of Thread
    {
        static void Main(string[] args)
        {
            Thread t = Thread.CurrentThread;
            t.Name = "Main Thread";
            Console.WriteLine("Current Running Thread Name is : " + t.Name);
            Console.ReadKey();
        }
    }
}
