using System;

namespace Method_overLoading
{
    class Program
    {

        virtual public void T1()
        {
            Console.WriteLine("This is method parentclass");  //using virtual keyword in parentclass for doing overriding
        }
        public void T1(int a)
        {
            Console.WriteLine("This is method with sigle argument" + a);
        }
        public void T1(int a, int b)
        {
            Console.WriteLine("This is method with double argument" + (a+b));
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            p.T1();
            p.T1(2);
            p.T1(2, 4);
            Console.ReadKey();
        }
    }
}
