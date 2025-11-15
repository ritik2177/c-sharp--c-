using System;

class SuperClass{
	
	//int n;
	public SuperClass(){  //default constructor
		Console.WriteLine("Constructor of SuperClass");
	}
	
	public SuperClass(int n){  //parameterized constructor
		Console.WriteLine("Constructor of SuperClass" + n);
	}
	public void Test1(){
		Console.WriteLine("This is SuperClass");
	}
}
class SubClass: SuperClass{
	public SubClass(): base(10){
		Console.WriteLine("Constructor of SubClass");
	}
	public void Test2(){
		Console.WriteLine("This is SubClass");
	}
}

class MainClass{
	public void Test3(){
		Console.WriteLine("This is MainClass");
	}
	static void Main(string[] args){
		//SuperClass sc;  //sc is parent class Variable
		SubClass t2 = new SubClass();  //t2 is instance of child class
		//sc = t2; //intializing parent class variable through child class instance to make refrence
		//t2.Test1();
		//t2.Test2();
		//sc.Test1();  
		//sc.Test2();
	}
}