using System;

class superClass{
	//rule 1.  :  if we declear constructor of parent class as a private then we cannot access the parent by child
	public superClass(){
		Console.WriteLine("This is the constructor of superclass");
	}
	public void Test1(){
			Console.WriteLine("This is parent Class");
	}
}

class subClass: superClass{
	public void Test2(){
			Console.WriteLine("This is Child Class");
	}
}

class mainClass{
	public void Test3(){
			Console.WriteLine("This is Main Class");
	}
	static void Main(string[] args){
		subClass s = new subClass();
		s.Test1();
		s.Test2();
		
		mainClass m = new mainClass();
		m.Test3();
	}
}