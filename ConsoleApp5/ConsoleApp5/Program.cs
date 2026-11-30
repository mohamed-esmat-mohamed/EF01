
Console.Write("Student Name : ");
string name = Console.ReadLine();



int age;

do
{
    Console.WriteLine("Enter your age:");

} while (!int.TryParse(Console.ReadLine(), out age) || age < 0);

Console.WriteLine("You are an Adult.");





double grade1, grade2, grade3;
do
{
    Console.WriteLine("Grade 1 :");
    double.TryParse(Console.ReadLine(), out grade1);

} while (grade1 < 0 || grade1 > 100);
do
{
    Console.WriteLine("Grade 2 :");
    double.TryParse(Console.ReadLine(), out grade2);

} while (grade2 < 0 || grade2 > 100);


do
{
    Console.WriteLine("Grade 3 :");
    double.TryParse(Console.ReadLine(), out grade3);

} while (grade3 < 0 || grade3 > 100);

double totalGrades = grade1 + grade2 + grade3;
double average = totalGrades / 3;

Console.WriteLine($"Total = {totalGrades}");
Console.WriteLine($"Average = {average}");


string status;

if (average >= 50)
{
    status = "Passed";
}
else
{
    status = "Failed";
}

string ageCategory;

if (age >= 18)
{
    ageCategory = "Adult";
}
else
{
    ageCategory = "Minor";
}
Console.WriteLine();
Console.WriteLine($"Student Name : {name}");
Console.WriteLine($"Age: {age} ({ageCategory})");
Console.WriteLine();
Console.WriteLine($"Total Grades : {totalGrades}");
Console.WriteLine($"Average : {average:F2}");
Console.WriteLine();
Console.WriteLine($"Status: {status}");




Console.ReadKey();