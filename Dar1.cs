using System.Collections.Generic;

namespace ConsoleApp1;

public class Playlist
{
    public LinkedList<string> songs = new LinkedList<string>();
    public LinkedListNode<string> current;
    public Playlist()
    {
        current = songs.AddLast("Песня 1");
        songs.AddLast("Песня 2");
        songs.AddLast("Песня 3");
    }

    public void SelectSong(string name)
    {
        var node = songs.First;

        while (node != null)
        {
            if (node.Value == name)
            {
                current = node;
                Console.WriteLine("выбрана песня: " + current.Value);
                return;
            }

            node = node.Next;
        }

        Console.WriteLine("песня не найдена");
    }

    public void Next()
    {
        var next = current.Next;

        if (next != null)
        {
            current = next;
            Console.WriteLine("мледующая песня: " + current.Value);
        }
        else
        {
            Console.WriteLine("это последняя песня");
        }
    }

    public void Previous()
    {
        var previous = current.Previous;

        if (previous != null)
        {
            current = previous;
            Console.WriteLine("предыдущая песня: " + current.Value);
        }
        else
        {
            Console.WriteLine("это первая песня");
        }
    }

    public void AddAfterCurrent(string name)
    {
        songs.AddAfter(current, name);
        Console.WriteLine("добавлена песня: " + name);
    }

    public void vivod()
    {
        var node = songs.First;

        Console.WriteLine("cписок песен:");

        while (node != null)
        {
            if (node == current)
            {
                Console.WriteLine(node.Value);
            }
            else
            {
                Console.WriteLine(node.Value);
            }

            node = node.Next;
        }
    }
}
