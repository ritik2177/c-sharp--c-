using System;

class FirstClass{
		static void Main(string[] args){
		SecondClass std = new SecondClass();
		ThirdClass tcr = new ThirdClass();
		
		std.Student();
		tcr.Teacher();
	}
}
class SecondClass{
	public void Student(){
		Console.WriteLine("Student Detail");
		Console.WriteLine("Name: Ritik kumar");
		Console.WriteLine("Age: 20");
	}
}
class ThirdClass{
	public void Teacher(){
		Console.WriteLine("Teacher Details");
		Console.WriteLine("Name: Praneet");
		Console.WriteLine("Age: 28");
	}
}