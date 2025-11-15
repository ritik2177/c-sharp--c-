using System;


namespace Method_overLoading
{
    class Class1: Program
    {
         public override void T1()  //using keyword override for making overriding // when we use new keyword then it called hidding
        {
            Console.WriteLine("This is childclass");
        }
        public void T1(int a, int b, int c)
        {
            Console.WriteLine("This is method three argument" + (a + b + c));
        }
        static void Main(string[] args)
        {
            Class1 p = new Class1();
            p.T1();
            p.T1(2);
            p.T1(2, 4);
            p.T1(2, 4, 6);
            Console.ReadKey();
        }
    }
}
