using System;

class Parameter{
	public Parameter(string name, int rollno){
		Console.WriteLine("Name : " + name);
		Console.WriteLine("Roll number : " + rollno);
		
	}
	static void Main(string[] args){
		Parameter p = new Parameter("Ritik", 12);
		
	}
}