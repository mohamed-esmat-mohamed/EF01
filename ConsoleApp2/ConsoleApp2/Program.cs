


using ConsoleApp2;
using System.Xml.Linq;
Class1[] emps = new Class1[2];

Class1.TEX=Convert.ToDouble(Console.ReadLine());

Class1 e1 = new Class1();
Console.Write("First Name : ");
e1.Fname = Console.ReadLine();

Console.Write("First Name : ");
e1.Lname = Console.ReadLine();

Console.Write("Wage : ");

e1.Wage = Convert.ToDouble(Console.ReadLine());

Console.Write("loggedHoure : ");

e1.loggedHoure = Convert.ToDouble(Console.ReadLine());


emps[0]= e1;

Console.WriteLine("Second");

Class1 e2= new Class1();


Console.Write("First Name : ");
e2.Fname = Console.ReadLine();

Console.Write("First Name : ");
e2.Lname = Console.ReadLine();

Console.Write("Wage : ");

e2.Wage = Convert.ToDouble(Console.ReadLine());

Console.Write("loggedHoure : ");

e2.loggedHoure = Convert.ToDouble(Console.ReadLine());
emps[1]= e2;
foreach (var emp in emps)
{
    var netSalary = emp.Wage * emp.loggedHoure - (emp.Wage * emp.loggedHoure * Class1.TEX);

    Console.WriteLine($"Frist Name : {emp.Fname}");
    Console.WriteLine($"Last Name : {emp.Lname}");
    Console.WriteLine($"Wage : {emp.Wage}");
    Console.WriteLine($"loggedHoure: {emp.loggedHoure}");
    Console.WriteLine($"Net Salary : {netSalary}");

}




Console.Read();


