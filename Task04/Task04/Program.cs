







static void Grades(int n , int m)
{
    double[,] Grade = new double[n, m];
    for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < m; j++)
        {
            Console.Write($"Student {i + 1} - Subject {j + 1} :");
            double.TryParse(Console.ReadLine(), out Grade[i, j]);

        }

    }
    for (int i = 0; i < n * m; i++)
    {
        int row = i / m; int col = i%m;
        Console.WriteLine(Grade[row, col] + "");
        if (col == m - 1)
        {
            Console.WriteLine("break");
        }

    }
}

Console.WriteLine("Enter Your StudentNamber");
int student;
int.TryParse(Console.ReadLine(), out student);


Console.WriteLine("Enter Your Subject");
int Subject;
int.TryParse(Console.ReadLine(), out Subject);

Grades(student, Subject);