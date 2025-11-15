using System;

class Employee{
	int emp_id;
	string emp_name;
	string emp_doj;
	string emp_dob;
	double emp_salary;
	string emp_post;
	int    emp_wh;
	string emp_address;
	
	public Employee(int emp_id, string emp_name, string emp_doj, string emp_dob, double emp_salary, string emp_post, int emp_wh, string emp_address ){
		this.emp_id = emp_id;
		this.emp_name = emp_name;
		this.emp_doj = emp_doj;
		this.emp_dob = emp_dob;
		this.emp_salary = emp_salary;
		this.emp_post = emp_post;
		this.emp_wh = emp_wh;
		this.emp_address = emp_address;
	}
	public void DisplayData(){
		Console.WriteLine("----------------------------");
		Console.WriteLine("Employee Id : " + emp_id);
		Console.WriteLine("Employee Name : " + emp_name);
		Console.WriteLine("Employee Date of Joing : " + emp_doj);
		Console.WriteLine("Employee Date of Birth : " + emp_dob);
		Console.WriteLine("Employee Salary : " + emp_salary);
		Console.WriteLine("Employee Post : " + emp_post);
		Console.WriteLine("Employee Working Hours : " + emp_wh);
		Console.WriteLine("Employee Address : " + emp_address);
		Console.WriteLine("----------------------------");

	}
	static void Main(string[] args){
		Employee e1 = new Employee(01, "Ritik", "12/06/2024", "15/06/2005", 45000.00, "JE", 8, "Railway colony");
		Employee e2 = new Employee(02, "Rohan", "10/09/2024", "15/06/2004", 40000.00, "CE", 8, "Rambag");
		Employee e3 = new Employee(03, "Raju", "11/07/2024", "15/06/2003", 42000.00, "EE", 8, "Kashol");
		Employee e4 = new Employee(04, "Kalu", "18/06/2024", "15/06/2002", 44000.00, "JE", 8, "Kotaparcha");
		Employee e5 = new Employee(05, "Kamlesh", "14/05/2024", "15/06/2001", 43000.00, "JE", 8, "Railway colony");
		e1.DisplayData();
		e2.DisplayData();
		e3.DisplayData();
		e4.DisplayData();
		e5.DisplayData();
		
	}
}
