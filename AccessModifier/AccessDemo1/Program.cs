using System;
//Accessing all type of member inside the same class

namespace AccessDemo1
{
    class Program  //bydefaul all the class have internal access aspecifier
    {
        private void Test1()
        {
            Console.WriteLine("private Method Test1");
        }
        internal void Test2()
        {
            Console.WriteLine("internal Method Test2");
        }
        public void Test3()
        {
            Console.WriteLine("public Method Test3");
        }
        protected void Test4()
        {
            Console.WriteLine("protected Method Test4");
        }
        internal protected void Test5()
        {
            Console.WriteLine("internal protected Method Test5");
        }
        static void Main(string[] args)
        {
            Program p = new Program();
            p.Test1();
            p.Test2();
            p.Test3();
            p.Test4();
            p.Test5();
            Console.ReadKey();
        }
    }
}
