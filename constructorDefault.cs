using System;

class constructor{
	public constructor(){
		Console.WriteLine("This is a default constructor");
	}
	static void Main(string[] args){
		constructor c = new constructor();
		Console.WriteLine("This is main function");
	}
}