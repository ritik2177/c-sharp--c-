using System;

class Car{
	int price;
	public Car(int price){
		this.price = price;
	}
	
	public Car(Car c1){
		price = c1.price;
	}
	public void Display(){
		Console.WriteLine("price of Car" + price);
	}
	static void Main(string[] args){
		Car c1 = new Car(4);
		Car c2 = new Car(c1);
		c2.Display();
	}
}
