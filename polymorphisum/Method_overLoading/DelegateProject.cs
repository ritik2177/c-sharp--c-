using System;

namespace Method_overLoading
{
    public delegate void addDelegate(int a, int b);
    class DelegateProject
    {
        public static void Add(int x, int y)
        {
            Console.WriteLine(x + y);
        }

        public static void Sub(int x, int y)
        {
            Console.WriteLine(x - y);
        }
        public static void mul(int x, int y)
        {
            Console.WriteLine(x * y);
        }
        static void Main(string[] args)
        {
            addDelegate ad = new addDelegate(Add);
            ad += Sub;
            ad += mul;
            //ad.Invoke(4.6, 'j');
          
            ad(5, 4);
            Console.ReadKey();
        }
    }
}
