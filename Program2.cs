using ConsoleApp1;

Playlist p = new Playlist();
p.vivod();
Console.WriteLine();
p.SelectSong("Песня 2");
p.Next();
p.Previous();
p.AddAfterCurrent("Новая песня");
p.Next();
Console.WriteLine();
p.vivod();
