using System.Collections.Generic;

namespace ConsoleApp1;

public class SiteHistory
{
    public Stack<string> pages = new Stack<string>();
    public void OpenPage(string name)
    {
        pages.Push(name);
        Console.WriteLine("открыта страница: " + name);
    }

    public void Back()
    {
        if (pages.Count > 1)
        {
            pages.Pop();
            Console.WriteLine("предыдущая страница: " + pages.Peek());
        }
        else
        {
            Console.WriteLine("прредыдущей страницы нет");
        }
    }
}
