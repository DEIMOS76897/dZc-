using ConsoleApp1;

SiteHistory h = new SiteHistory();
h.OpenPage("главная");
h.OpenPage("новости");
h.OpenPage("контакты");
Console.WriteLine();
h.Back();
h.Back();
h.Back();
