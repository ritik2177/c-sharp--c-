using System;


namespace Method_overLoading
{
    class Demo : UseAbstractClass
    {
        static void Main(string[] args)
        {
            UseAbstractClass u = new UseAbstractClass();
            u.Data();
            u.Display();
            Console.ReadKey();
        }
    }
    abstract class AbstractClass
    {
        public abstract void Display();
        public void Data()
        {
            Console.WriteLine("This is normal method is abstract class");
        }

    }
    class UseAbstractClass: AbstractClass
    {
        public override void Display()
        {
            Console.WriteLine("This is the abstract method body which is define in child class");
        
        }
    }
}
