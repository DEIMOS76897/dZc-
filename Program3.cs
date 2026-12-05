using ConsoleApp1;

StudentManager s = new StudentManager();
s.AddStudent(101, new Student("Иван", 18, 4.7));
s.AddStudent(102, new Student("Мария", 19, 4.9));
s.AddStudent(103, new Student("Алексей", 18, 4.2));
Console.WriteLine();
s.FindStudent(102);
Console.WriteLine();
s.DeleteStudent(101);
Console.WriteLine();
s.ShowAll();
