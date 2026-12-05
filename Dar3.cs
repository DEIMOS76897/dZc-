namespace ConsoleApp1;

public class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public double AverageGrade { get; set; }

    public Student(string n, int a, double g)
    {
        Name = n;
        Age = a;
        AverageGrade = g;
    }

    public void vivod()
    {
        Console.WriteLine("Имя:" + Name);
        Console.WriteLine("Возраст:" + Age);
        Console.WriteLine("Средний балл:" + AverageGrade);
    }
}
