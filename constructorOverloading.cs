using System;

class vehicale{
	public vehicale(){
		Console.WriteLine("Vehical use for transport");
	}
	public vehicale(string name){
		Console.WriteLine("Name of Vehical : " + name);
	}
	public vehicale(int noOfWheels, string fuelType){
		Console.WriteLine("Number of wheels : " + noOfWheels);
		Console.WriteLine("fuel type : " + fuelType);
	}
	
	static void Main(string[] args){
		vehicale v1 = new vehicale();
		vehicale v2 = new vehicale("TATA");
	}
	}
}