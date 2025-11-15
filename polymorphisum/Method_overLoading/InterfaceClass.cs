using System;

namespace Method_overLoading
{
    interface interfaceClass
    {
        void Method2();
    }
    class normalClass0
    {
        public void Method3()
        {
            Console.WriteLine("This is the normal method 0");
        }
    }
    class normalClass : normalClass0, interfaceClass
    {
        public void Method1()
        {
            Console.WriteLine("This is the normal class normal method");
        }

        public void Method2()
        {
            Console.WriteLine("This is the method of an interface class define here");
        }


    }

    class InterfaceClassDemo : normalClass
    {
        static void Main(string[] args)
        {
            normalClass n = new normalClass();
            n.Method1();
            n.Method2();
            n.Method3();
            Console.ReadKey();
        }
    }

 
}
