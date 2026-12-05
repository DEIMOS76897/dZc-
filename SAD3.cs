using System.Collections.Generic;

namespace ConsoleApp1;

public class StudentManager
{
    public Dictionary<int, Student> students = new Dictionary<int, Student>();

    public void AddStudent(int id, Student s)
    {
        if (!students.ContainsKey(id))
        {
            students.Add(id, s);
            Console.WriteLine("студент добавлен");
        }
        else
        {
            Console.WriteLine("акой ID уже существует");
        }
    }

    public void FindStudent(int id)
    {
        if (students.TryGetValue(id, out Student student))
        {
            Console.WriteLine("айди: " + id);
            student.vivod();
        }
        else
        {
            Console.WriteLine("студент не найден");
        }
    }

    public void DeleteStudent(int id)
    {
        if (students.Remove(id))
        {
            Console.WriteLine("студент удалён");
        }
        else
        {
            Console.WriteLine("студент не найден");
        }
    }

    public void ShowAll()
    {
        Console.WriteLine("все студенты:");

        foreach (var x in students)
        {
            Console.WriteLine();
            Console.WriteLine("айди: " + x.Key);
            x.Value.vivod();
        }
    }
}
