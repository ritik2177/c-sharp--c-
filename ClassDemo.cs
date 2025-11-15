using System;

class CallingClass{
	static void Main(string[] args){
		A a = new A();
		a.Display();
		B b = new B();
		b.Display();
		C c = new C();
		c.Display();
	}
	
}
class A{
	public void Display(){
		Console.WriteLine("This is the class A");
	}
	
}
class B{
	public void Display(){
		Console.WriteLine("This is the class B");
	}
}
class C{
	public void Display(){
		Console.WriteLine("This is the class C");
	}
}