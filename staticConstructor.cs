using System;

class staticDemo{
	static staticDemo(){
		Console.WriteLine("This is static consturctor");
	}
	
	public staticDemo(){
		Console.WriteLine("This is public consturctor");
	}
	static void Main(string[] args){
		staticDemo s = new staticDemo();
	}
	
}